using Npgsql;
using Stage.Backend.Contracts;
using Stage.Backend.Security;

namespace Stage.Backend.Services;

public sealed class UserService(NpgsqlDataSource dataSource) : IUserService
{
    private const int MaximumFailedAttempts = 5;

    public async Task<UserResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var normalizedSearch = search?.Trim();
        var sql = string.IsNullOrEmpty(normalizedSearch)
            ? UserSelect + " ORDER BY u.MATRICULE_UTILISATEUR"
            : UserSelect + """

                WHERE u.LOGIN ILIKE @pattern
                   OR u.NOM ILIKE @pattern
                   OR COALESCE(u.PRENOM, '') ILIKE @pattern
                   OR COALESCE(u.EMAIL, '') ILIKE @pattern
                   OR COALESCE(u.TELEPHONE, '') ILIKE @pattern
                   OR EXISTS (
                       SELECT 1
                       FROM POSSEDER_ROLE ur
                       JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
                       WHERE ur.MATRICULE_UTILISATEUR = u.MATRICULE_UTILISATEUR
                         AND (r.CODE_ROLE ILIKE @pattern OR COALESCE(r.LIBELLE_ROLE, '') ILIKE @pattern)
                   )
                ORDER BY u.MATRICULE_UTILISATEUR
                """;
        await using var command = new NpgsqlCommand(sql, connection);
        if (!string.IsNullOrEmpty(normalizedSearch))
        {
            command.Parameters.AddWithValue("pattern", $"%{normalizedSearch}%");
        }

        var users = new List<UserResponse>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(ReadUser(reader));
        }

        return users;
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        var name = request.Name.Trim();
        if (login.Length == 0 || name.Length == 0)
        {
            throw new ArgumentException("Login and name are required.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var role = new NpgsqlCommand(
            "SELECT CODE_ROLE FROM ROLE WHERE NUMERO_ROLE = @roleId",
            connection,
            transaction))
        {
            role.Parameters.AddWithValue("roleId", request.RoleId);
            var roleCode = await role.ExecuteScalarAsync(cancellationToken) as string;
            if (roleCode is null || !RoleCatalog.CanRequestAtRegistration(roleCode))
            {
                throw new ArgumentException(
                    "Choose an existing business role available for registration.");
            }
        }

        await using var command = new NpgsqlCommand(
            """
            INSERT INTO UTILISATEUR
                (LOGIN, MOT_DE_PASSE_HASH, NOM, PRENOM, EMAIL, TELEPHONE, EST_ACTIF)
            VALUES
                (@login, @passwordHash, @name, @firstName, @email, @phone, @isActive)
            RETURNING MATRICULE_UTILISATEUR
            """, connection, transaction);
        AddUserParameters(command, login, name, request.FirstName, request.Email, request.Phone);
        command.Parameters.AddWithValue("passwordHash", PasswordHasher.Hash(request.Password));
        command.Parameters.AddWithValue("isActive", isActive);
        var id = (int)(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("The user was not created."));
        await using (var assign = new NpgsqlCommand(
            """
            INSERT INTO POSSEDER_ROLE (MATRICULE_UTILISATEUR, NUMERO_ROLE)
            VALUES (@userId, @roleId)
            """, connection, transaction))
        {
            assign.Parameters.AddWithValue("userId", id);
            assign.Parameters.AddWithValue("roleId", request.RoleId);
            await assign.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<UserResponse> UpdateAsync(
        int id,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        var name = request.Name.Trim();
        if (login.Length == 0 || name.Length == 0)
        {
            throw new ArgumentException("Login and name are required.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var sql = request.NewPassword is null
            ? """
              UPDATE UTILISATEUR
              SET LOGIN = @login, NOM = @name, PRENOM = @firstName, EMAIL = @email, TELEPHONE = @phone
              WHERE MATRICULE_UTILISATEUR = @id
              """
            : """
              UPDATE UTILISATEUR
              SET LOGIN = @login, NOM = @name, PRENOM = @firstName, EMAIL = @email,
                  TELEPHONE = @phone, MOT_DE_PASSE_HASH = @passwordHash
              WHERE MATRICULE_UTILISATEUR = @id
              """;
        await using var command = new NpgsqlCommand(sql, connection);
        await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken);
        AddUserParameters(command, login, name, request.FirstName, request.Email, request.Phone);
        command.Parameters.AddWithValue("id", id);
        if (request.NewPassword is not null)
        {
            command.Parameters.AddWithValue("passwordHash", PasswordHasher.Hash(request.NewPassword));
        }

        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
        {
            throw new KeyNotFoundException();
        }

        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<UserResponse> SetStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            UPDATE UTILISATEUR
            SET EST_ACTIF = @isActive,
                NB_ECHECS_CONNEXION = CASE WHEN @isActive THEN 0 ELSE NB_ECHECS_CONNEXION END
            WHERE MATRICULE_UTILISATEUR = @id
              AND (@isActive = FALSE OR
                   (DATE_SUPPRESSION_DEMANDEE IS NULL AND DATE_SUPPRESSION_EFFECTIVE IS NULL))
            """, connection);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("isActive", isActive);
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
        {
            await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken);
            throw new KeyNotFoundException();
        }

        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task ChangePasswordAsync(
        int id,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string passwordHash;
        await using (var read = new NpgsqlCommand(
            """
            SELECT MOT_DE_PASSE_HASH
            FROM UTILISATEUR
            WHERE MATRICULE_UTILISATEUR = @id
              AND DATE_SUPPRESSION_DEMANDEE IS NULL
              AND DATE_SUPPRESSION_EFFECTIVE IS NULL
            FOR UPDATE
            """, connection, transaction))
        {
            read.Parameters.AddWithValue("id", id);
            passwordHash = await read.ExecuteScalarAsync(cancellationToken) as string
                ?? throw new KeyNotFoundException();
        }

        if (!PasswordHasher.Verify(request.CurrentPassword, passwordHash))
        {
            throw new ArgumentException("L’ancien mot de passe est incorrect.");
        }

        await UpdatePasswordAsync(
            connection, transaction, id, request.NewPassword, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task ResetPasswordAsync(
        int id,
        ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken, transaction);
        await UpdatePasswordAsync(
            connection, transaction, id, request.NewPassword, cancellationToken);
        await using var revoke = new NpgsqlCommand(
            "UPDATE SESSION_API SET EST_REVOQUEE = TRUE WHERE MATRICULE_UTILISATEUR = @id",
            connection,
            transaction);
        revoke.Parameters.AddWithValue("id", id);
        await revoke.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<UserResponse> RequestDeletionAsync(
        int id,
        string? currentPassword,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string passwordHash;
        await using (var read = new NpgsqlCommand(
            """
            SELECT MOT_DE_PASSE_HASH
            FROM UTILISATEUR
            WHERE MATRICULE_UTILISATEUR = @id
              AND DATE_SUPPRESSION_DEMANDEE IS NULL
              AND DATE_SUPPRESSION_EFFECTIVE IS NULL
            FOR UPDATE
            """, connection, transaction))
        {
            read.Parameters.AddWithValue("id", id);
            passwordHash = await read.ExecuteScalarAsync(cancellationToken) as string
                ?? throw new KeyNotFoundException();
        }

        if (currentPassword is not null && !PasswordHasher.Verify(currentPassword, passwordHash))
        {
            throw new ArgumentException("Le mot de passe est incorrect.");
        }

        await using (var serialization = new NpgsqlCommand(
            "SELECT pg_advisory_xact_lock(458721039)",
            connection,
            transaction))
        {
            await serialization.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var protectLastAdmin = new NpgsqlCommand(
            """
            SELECT EXISTS (
                SELECT 1
                FROM POSSEDER_ROLE ur
                JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
                WHERE ur.MATRICULE_UTILISATEUR = @id AND r.CODE_ROLE = 'ADMIN'
            ) AND NOT EXISTS (
                SELECT 1
                FROM UTILISATEUR other
                JOIN POSSEDER_ROLE ur ON ur.MATRICULE_UTILISATEUR = other.MATRICULE_UTILISATEUR
                JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
                WHERE other.MATRICULE_UTILISATEUR <> @id
                  AND other.EST_ACTIF = TRUE
                  AND other.DATE_SUPPRESSION_DEMANDEE IS NULL
                  AND other.DATE_SUPPRESSION_EFFECTIVE IS NULL
                  AND r.CODE_ROLE = 'ADMIN'
            )
            """, connection, transaction))
        {
            protectLastAdmin.Parameters.AddWithValue("id", id);
            if ((bool)(await protectLastAdmin.ExecuteScalarAsync(cancellationToken)
                ?? throw new InvalidOperationException()))
            {
                throw new InvalidOperationException(
                    "La suppression est bloquée : cet utilisateur est le dernier administrateur actif.");
            }
        }

        await using (var schedule = new NpgsqlCommand(
            """
            UPDATE UTILISATEUR
            SET EST_ACTIF = FALSE,
                DATE_SUPPRESSION_DEMANDEE = CURRENT_TIMESTAMP
            WHERE MATRICULE_UTILISATEUR = @id
            """, connection, transaction))
        {
            schedule.Parameters.AddWithValue("id", id);
            await schedule.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var revoke = new NpgsqlCommand(
            "UPDATE SESSION_API SET EST_REVOQUEE = TRUE WHERE MATRICULE_UTILISATEUR = @id",
            connection,
            transaction))
        {
            revoke.Parameters.AddWithValue("id", id);
            await revoke.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<UserResponse> ActivateAsync(
        int id,
        ActivateUserRequest request,
        CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        var name = request.Name.Trim();
        var roleIds = request.RoleIds;
        if (login.Length == 0 || name.Length == 0)
        {
            throw new ArgumentException("Login and name are required.");
        }

        if (roleIds.Length == 0
            || roleIds.Any(roleId => roleId <= 0)
            || roleIds.Distinct().Count() != roleIds.Length)
        {
            throw new ArgumentException("At least one unique, positive role identifier is required.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var exists = new NpgsqlCommand(
            "SELECT 1 FROM UTILISATEUR WHERE MATRICULE_UTILISATEUR = @id FOR UPDATE",
            connection,
            transaction))
        {
            exists.Parameters.AddWithValue("id", id);
            if (await exists.ExecuteScalarAsync(cancellationToken) is null)
            {
                throw new KeyNotFoundException();
            }
            await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken, transaction);
        }

        await using (var validate = new NpgsqlCommand(
            "SELECT COUNT(*) FROM ROLE WHERE NUMERO_ROLE = ANY(@roleIds)",
            connection,
            transaction))
        {
            validate.Parameters.AddWithValue("roleIds", roleIds);
            if ((long)(await validate.ExecuteScalarAsync(cancellationToken)
                ?? throw new InvalidOperationException()) != roleIds.Length)
            {
                throw new ArgumentException("One or more role identifiers do not exist.");
            }
        }

        await using (var update = new NpgsqlCommand(
            """
            UPDATE UTILISATEUR
            SET LOGIN = @login, NOM = @name, PRENOM = @firstName, EMAIL = @email,
                TELEPHONE = @phone, EST_ACTIF = TRUE, NB_ECHECS_CONNEXION = 0
            WHERE MATRICULE_UTILISATEUR = @id
            """, connection, transaction))
        {
            AddUserParameters(update, login, name, request.FirstName, request.Email, request.Phone);
            update.Parameters.AddWithValue("id", id);
            await update.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var remove = new NpgsqlCommand(
            "DELETE FROM POSSEDER_ROLE WHERE MATRICULE_UTILISATEUR = @id",
            connection,
            transaction))
        {
            remove.Parameters.AddWithValue("id", id);
            await remove.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var roleId in roleIds)
        {
            await using var assign = new NpgsqlCommand(
                """
                INSERT INTO POSSEDER_ROLE (MATRICULE_UTILISATEUR, NUMERO_ROLE)
                VALUES (@id, @roleId)
                """, connection, transaction);
            assign.Parameters.AddWithValue("id", id);
            assign.Parameters.AddWithValue("roleId", roleId);
            await assign.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<UserResponse> UnlockAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken);
        await using var command = new NpgsqlCommand(
            "UPDATE UTILISATEUR SET NB_ECHECS_CONNEXION = 0 WHERE MATRICULE_UTILISATEUR = @id",
            connection);
        command.Parameters.AddWithValue("id", id);
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
        {
            throw new KeyNotFoundException();
        }

        return await GetByIdAsync(connection, id, cancellationToken);
    }

    public async Task<UserResponse> AssignRolesAsync(
        int id,
        IReadOnlyList<int> roleIds,
        CancellationToken cancellationToken)
    {
        if (roleIds.Count != roleIds.Distinct().Count() || roleIds.Any(roleId => roleId <= 0))
        {
            throw new ArgumentException("Role identifiers must be unique positive integers.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var exists = new NpgsqlCommand(
            "SELECT 1 FROM UTILISATEUR WHERE MATRICULE_UTILISATEUR = @id FOR UPDATE",
            connection, transaction))
        {
            exists.Parameters.AddWithValue("id", id);
            if (await exists.ExecuteScalarAsync(cancellationToken) is null)
            {
                throw new KeyNotFoundException();
            }
            await EnsureUserIsNotPendingDeletionAsync(connection, id, cancellationToken, transaction);
        }

        if (roleIds.Count > 0)
        {
            await using var validate = new NpgsqlCommand(
                "SELECT COUNT(*) FROM ROLE WHERE NUMERO_ROLE = ANY(@roleIds)",
                connection, transaction);
            validate.Parameters.AddWithValue("roleIds", roleIds.ToArray());
            if ((long)(await validate.ExecuteScalarAsync(cancellationToken)
                ?? throw new InvalidOperationException()) != roleIds.Count)
            {
                throw new ArgumentException("One or more role identifiers do not exist.");
            }
        }

        await using (var remove = new NpgsqlCommand(
            "DELETE FROM POSSEDER_ROLE WHERE MATRICULE_UTILISATEUR = @id",
            connection, transaction))
        {
            remove.Parameters.AddWithValue("id", id);
            await remove.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var roleId in roleIds)
        {
            await using var add = new NpgsqlCommand(
                """
                INSERT INTO POSSEDER_ROLE (MATRICULE_UTILISATEUR, NUMERO_ROLE)
                VALUES (@id, @roleId)
                """, connection, transaction);
            add.Parameters.AddWithValue("id", id);
            add.Parameters.AddWithValue("roleId", roleId);
            await add.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(connection, id, cancellationToken);
    }

    private static async Task<UserResponse> GetByIdAsync(
        NpgsqlConnection connection,
        int id,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(UserSelect + " WHERE u.MATRICULE_UTILISATEUR = @id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new KeyNotFoundException();
        }

        return ReadUser(reader);
    }

    private static async Task EnsureUserIsNotPendingDeletionAsync(
        NpgsqlConnection connection,
        int id,
        CancellationToken cancellationToken,
        NpgsqlTransaction? transaction = null)
    {
        await using var command = new NpgsqlCommand(
            """
            SELECT DATE_SUPPRESSION_DEMANDEE IS NOT NULL
                   OR DATE_SUPPRESSION_EFFECTIVE IS NOT NULL
            FROM UTILISATEUR
            WHERE MATRICULE_UTILISATEUR = @id
            FOR UPDATE
            """, connection, transaction);
        command.Parameters.AddWithValue("id", id);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is null)
        {
            throw new KeyNotFoundException();
        }

        if ((bool)result)
        {
            throw new InvalidOperationException(
                "Ce compte est en cours de suppression et ne peut plus être modifié.");
        }
    }

    private static async Task UpdatePasswordAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int id,
        string password,
        CancellationToken cancellationToken)
    {
        await using var update = new NpgsqlCommand(
            "UPDATE UTILISATEUR SET MOT_DE_PASSE_HASH = @hash WHERE MATRICULE_UTILISATEUR = @id",
            connection,
            transaction);
        update.Parameters.AddWithValue("id", id);
        update.Parameters.AddWithValue("hash", PasswordHasher.Hash(password));
        if (await update.ExecuteNonQueryAsync(cancellationToken) == 0)
        {
            throw new KeyNotFoundException();
        }
    }

    private static UserResponse ReadUser(NpgsqlDataReader reader)
    {
        return new UserResponse(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.IsDBNull(3) ? null : reader.GetString(3),
            reader.IsDBNull(4) ? null : reader.GetString(4),
            reader.IsDBNull(5) ? null : reader.GetString(5),
            reader.GetBoolean(6),
            reader.GetInt16(7),
            reader.GetInt16(7) >= MaximumFailedAttempts,
            reader.GetFieldValue<DateTimeOffset>(9),
            reader.IsDBNull(8) ? null : reader.GetFieldValue<DateTimeOffset>(8),
            reader.GetFieldValue<string[]>(10),
            reader.GetFieldValue<string[]>(11),
            reader.IsDBNull(12) ? null : reader.GetFieldValue<DateTimeOffset>(12),
            reader.IsDBNull(12) ? null : reader.GetFieldValue<DateTimeOffset>(12).AddDays(30),
            reader.IsDBNull(13) ? null : reader.GetFieldValue<DateTimeOffset>(13));
    }

    private static void AddUserParameters(
        NpgsqlCommand command,
        string login,
        string name,
        string? firstName,
        string? email,
        string? phone)
    {
        command.Parameters.AddWithValue("login", login);
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("firstName", (object?)firstName ?? DBNull.Value);
        command.Parameters.AddWithValue("email", (object?)email ?? DBNull.Value);
        command.Parameters.AddWithValue("phone", (object?)phone ?? DBNull.Value);
    }

    private const string UserSelect =
        """
        SELECT u.MATRICULE_UTILISATEUR, u.LOGIN, u.NOM, u.PRENOM, u.EMAIL, u.TELEPHONE,
               u.EST_ACTIF, u.NB_ECHECS_CONNEXION,
               u.DATE_DERNIERE_CONNEXION AT TIME ZONE current_setting('TIMEZONE')
                   AS DATE_DERNIERE_CONNEXION,
               u.DATE_CREATION AT TIME ZONE current_setting('TIMEZONE') AS DATE_CREATION,
               ARRAY(
                   SELECT r.CODE_ROLE
                   FROM POSSEDER_ROLE ur
                   JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
                   WHERE ur.MATRICULE_UTILISATEUR = u.MATRICULE_UTILISATEUR
                   ORDER BY r.CODE_ROLE
               ) AS ROLES,
               ARRAY(
                   SELECT DISTINCT p.CODE_PERMISSION
                   FROM POSSEDER_ROLE ur
                   JOIN ACCORDER a ON a.NUMERO_ROLE = ur.NUMERO_ROLE
                   JOIN PERMISSION p ON p.NUMERO_PERMISSION = a.NUMERO_PERMISSION
                   WHERE ur.MATRICULE_UTILISATEUR = u.MATRICULE_UTILISATEUR
                   ORDER BY p.CODE_PERMISSION
               ) AS PERMISSIONS,
               u.DATE_SUPPRESSION_DEMANDEE,
               u.DATE_SUPPRESSION_EFFECTIVE
        FROM UTILISATEUR u
        """;
}
