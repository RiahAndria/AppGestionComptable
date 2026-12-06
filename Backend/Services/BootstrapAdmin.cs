using Microsoft.Extensions.Configuration;
using Npgsql;
using Stage.Backend.Security;

namespace Stage.Backend.Services;

internal static class BootstrapAdmin
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var login = configuration["BootstrapAdmin:Login"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (login.Length > 50 || password.Length < 12)
        {
            throw new InvalidOperationException(
                "Bootstrap administrator login must be at most 50 characters and password at least 12 characters.");
        }

        var dataSource = services.GetRequiredService<NpgsqlDataSource>();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var bootstrapLock = new NpgsqlCommand(
            "SELECT pg_advisory_xact_lock(74121532026)",
            connection,
            transaction))
        {
            await bootstrapLock.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var role = new NpgsqlCommand(
            """
            INSERT INTO ROLE (CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE)
            VALUES ('ADMIN', 'Administrateur', 'Administration des comptes et des rôles')
            ON CONFLICT (CODE_ROLE) DO NOTHING
            """, connection, transaction))
        {
            await role.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var hasAdmin = new NpgsqlCommand(
            """
            SELECT EXISTS (
                SELECT 1
                FROM POSSEDER_ROLE ur
                JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
                WHERE r.CODE_ROLE = 'ADMIN'
            )
            """, connection, transaction))
        {
            if ((bool)(await hasAdmin.ExecuteScalarAsync(cancellationToken)
                ?? throw new InvalidOperationException()))
            {
                await transaction.CommitAsync(cancellationToken);
                return;
            }
        }

        int userId;
        await using (var findUser = new NpgsqlCommand(
            "SELECT MATRICULE_UTILISATEUR FROM UTILISATEUR WHERE LOWER(LOGIN) = LOWER(@login)",
            connection, transaction))
        {
            findUser.Parameters.AddWithValue("login", login.Trim());
            var existing = await findUser.ExecuteScalarAsync(cancellationToken);
            if (existing is null)
            {
                await using var createUser = new NpgsqlCommand(
                    """
                    INSERT INTO UTILISATEUR (LOGIN, MOT_DE_PASSE_HASH, NOM, EST_ACTIF)
                    VALUES (@login, @passwordHash, 'Administrateur', TRUE)
                    RETURNING MATRICULE_UTILISATEUR
                    """, connection, transaction);
                createUser.Parameters.AddWithValue("login", login.Trim());
                createUser.Parameters.AddWithValue("passwordHash", PasswordHasher.Hash(password));
                userId = (int)(await createUser.ExecuteScalarAsync(cancellationToken)
                    ?? throw new InvalidOperationException());
            }
            else
            {
                throw new InvalidOperationException(
                    "The bootstrap login already belongs to a non-administrator account.");
            }
        }

        await using (var assign = new NpgsqlCommand(
            """
            INSERT INTO POSSEDER_ROLE (MATRICULE_UTILISATEUR, NUMERO_ROLE)
            SELECT @userId, NUMERO_ROLE FROM ROLE WHERE CODE_ROLE = 'ADMIN'
            ON CONFLICT DO NOTHING
            """, connection, transaction))
        {
            assign.Parameters.AddWithValue("userId", userId);
            await assign.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }
}
