using Npgsql;
using NpgsqlTypes;
using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public sealed class AccountingExerciseService(NpgsqlDataSource dataSource) : IAccountingExerciseService
{
    public async Task<IReadOnlyList<AccountingExerciseResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await ReadExercisesAsync(connection, null, cancellationToken);
    }

    public async Task<AccountingExerciseResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return (await ReadExercisesAsync(connection, id, cancellationToken)).SingleOrDefault();
    }

    public async Task<AccountingExerciseResponse> CreateAsync(
        CreateAccountingExerciseRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (code.Length == 0)
        {
            throw new ArgumentException("Le code de l’exercice est obligatoire.");
        }

        if (request.EndDate < request.StartDate)
        {
            throw new ArgumentException("La date de clôture doit être égale ou postérieure à la date d’ouverture.");
        }

        var periodCount = (request.EndDate.Year - request.StartDate.Year) * 12
            + request.EndDate.Month - request.StartDate.Month + 1;
        if (periodCount > short.MaxValue)
        {
            throw new ArgumentException("La durée de l’exercice dépasse le nombre maximal de périodes.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO EXERCICE_COMPTABLE
                (CODE_EXERCICE, LIBELLE_EXERCICE, DATE_OUVERTURE, DATE_CLOTURE, STATUT_EXERCICE)
            VALUES (@code, @label, @startDate, @endDate, @status)
            RETURNING NUMERO_EXERCICE
            """, connection, transaction);
        command.Parameters.AddWithValue("code", code);
        command.Parameters.AddWithValue("label", (object?)request.Label?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("startDate", NpgsqlDbType.Date, request.StartDate);
        command.Parameters.AddWithValue("endDate", NpgsqlDbType.Date, request.EndDate);
        command.Parameters.AddWithValue("status", request.IsActive ? "OUVERT" : "CLOTURE");
        var id = (int)(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("L’exercice comptable n’a pas été créé."));
        await transaction.CommitAsync(cancellationToken);
        return await GetRequiredByIdAsync(id, cancellationToken);
    }

    public async Task<AccountingExerciseResponse> CloseAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var status = await GetStatusForUpdateAsync(connection, transaction, id, cancellationToken);
        if (!string.Equals(status, "OUVERT", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Seul un exercice ouvert peut être clôturé.");
        }

        await using (var pendingEntries = new NpgsqlCommand(
            """
            SELECT COUNT(*)
            FROM ECRITURE
            WHERE NUMERO_EXERCICE = @id AND STATUT_ECRITURE = 'PROVISOIRE'
            """, connection, transaction))
        {
            pendingEntries.Parameters.AddWithValue("id", id);
            var count = (long)(await pendingEntries.ExecuteScalarAsync(cancellationToken) ?? 0L);
            if (count > 0)
            {
                throw new InvalidOperationException(
                    $"Impossible de clôturer l’exercice : {count} écriture(s) provisoire(s) subsistent.");
            }
        }

        await using (var close = new NpgsqlCommand(
            "UPDATE EXERCICE_COMPTABLE SET STATUT_EXERCICE = 'CLOTURE' WHERE NUMERO_EXERCICE = @id",
            connection,
            transaction))
        {
            close.Parameters.AddWithValue("id", id);
            await close.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetRequiredByIdAsync(id, cancellationToken);
    }

    public async Task<AccountingExerciseResponse> LockAsync(
        int id,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var status = await GetStatusForUpdateAsync(connection, transaction, id, cancellationToken);
        if (!string.Equals(status, "CLOTURE", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Seul un exercice clôturé peut être verrouillé.");
        }

        await using var command = new NpgsqlCommand(
            """
            UPDATE EXERCICE_COMPTABLE
            SET STATUT_EXERCICE = 'VERROUILLE',
                DATE_VERROUILLAGE = CURRENT_TIMESTAMP,
                MATRICULE_UTILISATEUR_VERROUILLEUR = @userId
            WHERE NUMERO_EXERCICE = @id
            """, connection, transaction);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("userId", userId);
        await command.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return await GetRequiredByIdAsync(id, cancellationToken);
    }

    public async Task<AccountingExerciseResponse> ClosePastPeriodsAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var status = await GetStatusForUpdateAsync(connection, transaction, id, cancellationToken);
        if (!string.Equals(status, "OUVERT", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Les périodes ne peuvent être fermées que dans un exercice ouvert.");
        }

        await using (var command = new NpgsqlCommand(
            """
            UPDATE PERIODE_COMPTABLE
            SET STATUT_PERIODE = 'FERMEE'
            WHERE NUMERO_EXERCICE = @id
              AND DATE_FIN < CURRENT_DATE
              AND STATUT_PERIODE = 'OUVERTE'
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("id", id);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetRequiredByIdAsync(id, cancellationToken);
    }

    public async Task<AccountingExerciseResponse> SetPeriodStatusAsync(
        int exerciseId,
        int periodId,
        bool isOpen,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string exerciseStatus;
        await using (var read = new NpgsqlCommand(
            """
            SELECT e.STATUT_EXERCICE
            FROM EXERCICE_COMPTABLE e
            JOIN PERIODE_COMPTABLE p ON p.NUMERO_EXERCICE = e.NUMERO_EXERCICE
            WHERE e.NUMERO_EXERCICE = @exerciseId AND p.CODE_PERIODE = @periodId
            FOR UPDATE OF e, p
            """, connection, transaction))
        {
            read.Parameters.AddWithValue("exerciseId", exerciseId);
            read.Parameters.AddWithValue("periodId", periodId);
            exerciseStatus = await read.ExecuteScalarAsync(cancellationToken) as string
                ?? throw new KeyNotFoundException();
        }

        if (!string.Equals(exerciseStatus, "OUVERT", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Les périodes ne sont modifiables que dans un exercice ouvert.");
        }

        await using (var update = new NpgsqlCommand(
            """
            UPDATE PERIODE_COMPTABLE
            SET STATUT_PERIODE = @status
            WHERE NUMERO_EXERCICE = @exerciseId AND CODE_PERIODE = @periodId
            """, connection, transaction))
        {
            update.Parameters.AddWithValue("status", isOpen ? "OUVERTE" : "FERMEE");
            update.Parameters.AddWithValue("exerciseId", exerciseId);
            update.Parameters.AddWithValue("periodId", periodId);
            if (await update.ExecuteNonQueryAsync(cancellationToken) == 0)
            {
                throw new KeyNotFoundException();
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetRequiredByIdAsync(exerciseId, cancellationToken);
    }

    private async Task<AccountingExerciseResponse> GetRequiredByIdAsync(
        int id,
        CancellationToken cancellationToken) =>
        await GetByIdAsync(id, cancellationToken)
        ?? throw new InvalidOperationException("L’exercice comptable mis à jour est introuvable.");

    private static async Task<string> GetStatusForUpdateAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int id,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(
            "SELECT STATUT_EXERCICE FROM EXERCICE_COMPTABLE WHERE NUMERO_EXERCICE = @id FOR UPDATE",
            connection,
            transaction);
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteScalarAsync(cancellationToken) as string
            ?? throw new KeyNotFoundException();
    }

    private static async Task<IReadOnlyList<AccountingExerciseResponse>> ReadExercisesAsync(
        NpgsqlConnection connection,
        int? id,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(
            """
            SELECT e.NUMERO_EXERCICE, e.CODE_EXERCICE, e.LIBELLE_EXERCICE,
                   e.DATE_OUVERTURE, e.DATE_CLOTURE, e.STATUT_EXERCICE,
                   e.DATE_VERROUILLAGE, u.NOM, u.PRENOM,
                   (SELECT COUNT(*)::int
                    FROM ECRITURE draft
                    WHERE draft.NUMERO_EXERCICE = e.NUMERO_EXERCICE
                      AND draft.STATUT_ECRITURE = 'PROVISOIRE') AS PROVISIONAL_ENTRY_COUNT,
                   p.CODE_PERIODE, p.NUMERO_PERIODE, p.DATE_DEBUT, p.DATE_FIN, p.STATUT_PERIODE,
                   (SELECT COUNT(*)::int
                    FROM ECRITURE entry
                    WHERE entry.NUMERO_EXERCICE = p.NUMERO_EXERCICE
                      AND entry.DATE_COMPTABLE BETWEEN p.DATE_DEBUT AND p.DATE_FIN) AS ENTRY_COUNT,
                   (SELECT COUNT(*)::int
                    FROM ECRITURE entry
                    WHERE entry.NUMERO_EXERCICE = p.NUMERO_EXERCICE
                      AND entry.DATE_COMPTABLE BETWEEN p.DATE_DEBUT AND p.DATE_FIN
                      AND entry.STATUT_ECRITURE = 'PROVISOIRE') AS PERIOD_PROVISIONAL_ENTRY_COUNT
            FROM EXERCICE_COMPTABLE e
            LEFT JOIN UTILISATEUR u
              ON u.MATRICULE_UTILISATEUR = e.MATRICULE_UTILISATEUR_VERROUILLEUR
            LEFT JOIN PERIODE_COMPTABLE p ON p.NUMERO_EXERCICE = e.NUMERO_EXERCICE
            WHERE @id IS NULL OR e.NUMERO_EXERCICE = @id
            ORDER BY CASE e.STATUT_EXERCICE WHEN 'OUVERT' THEN 0 WHEN 'CLOTURE' THEN 1 ELSE 2 END,
                     e.DATE_OUVERTURE DESC, p.NUMERO_PERIODE
            """, connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, (object?)id ?? DBNull.Value);

        var exercises = new Dictionary<int, ExerciseBuilder>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var exerciseId = reader.GetInt32(0);
            if (!exercises.TryGetValue(exerciseId, out var exercise))
            {
                var lockedBy = string.Join(
                    " ",
                    new[] { reader.IsDBNull(8) ? null : reader.GetString(8), reader.IsDBNull(7) ? null : reader.GetString(7) }
                        .Where(value => !string.IsNullOrWhiteSpace(value)));
                exercise = new ExerciseBuilder(
                    exerciseId,
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.GetFieldValue<DateOnly>(3),
                    reader.GetFieldValue<DateOnly>(4),
                    reader.GetString(5),
                    reader.IsDBNull(6) ? null : reader.GetFieldValue<DateTimeOffset>(6),
                    string.IsNullOrWhiteSpace(lockedBy) ? null : lockedBy,
                    reader.GetInt32(9));
                exercises.Add(exerciseId, exercise);
            }

            if (!reader.IsDBNull(10))
            {
                exercise.Periods.Add(new AccountingPeriodResponse(
                    reader.GetInt32(10),
                    reader.GetInt16(11),
                    reader.GetFieldValue<DateOnly>(12),
                    reader.GetFieldValue<DateOnly>(13),
                    reader.GetString(14),
                    reader.GetInt32(15),
                    reader.GetInt32(16)));
            }
        }

        return exercises.Values.Select(exercise => exercise.ToResponse()).ToArray();
    }

    private sealed class ExerciseBuilder(
        int id,
        string code,
        string? label,
        DateOnly startDate,
        DateOnly endDate,
        string status,
        DateTimeOffset? lockedAt,
        string? lockedBy,
        int provisionalEntryCount)
    {
        public List<AccountingPeriodResponse> Periods { get; } = [];

        public AccountingExerciseResponse ToResponse() =>
            new(id, code, label, startDate, endDate, status, lockedAt, lockedBy, provisionalEntryCount, Periods);
    }
}
