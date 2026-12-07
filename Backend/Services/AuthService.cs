using System.Security.Cryptography;
using System.Text;
using Npgsql;
using Stage.Backend.Contracts;
using Stage.Backend.Security;

namespace Stage.Backend.Services;

public sealed class AuthService(NpgsqlDataSource dataSource) : IAuthService
{
    private const int MaximumFailedAttempts = 5;
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);

    public async Task<SessionResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT MATRICULE_UTILISATEUR, LOGIN, MOT_DE_PASSE_HASH, NOM, PRENOM,
                   EST_ACTIF, NB_ECHECS_CONNEXION
            FROM UTILISATEUR
            WHERE LOWER(LOGIN) = LOWER(@login)
            FOR UPDATE
            """, connection, transaction);
        command.Parameters.AddWithValue("login", login);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            await reader.DisposeAsync();
            PasswordHasher.Verify(request.Password, null);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var userId = reader.GetInt32(0);
        var canonicalLogin = reader.GetString(1);
        var storedHash = reader.GetString(2);
        var name = reader.GetString(3);
        var firstName = reader.IsDBNull(4) ? null : reader.GetString(4);
        var isActive = reader.GetBoolean(5);
        var failedAttempts = reader.GetInt16(6);
        await reader.DisposeAsync();

        var passwordMatches = PasswordHasher.Verify(request.Password, storedHash);
        if (!isActive || failedAttempts >= MaximumFailedAttempts || !passwordMatches)
        {
            if (isActive && failedAttempts < MaximumFailedAttempts && !passwordMatches)
            {
                await using var update = new NpgsqlCommand(
                    """
                    UPDATE UTILISATEUR
                    SET NB_ECHECS_CONNEXION = LEAST(NB_ECHECS_CONNEXION + 1, @maximum)
                    WHERE MATRICULE_UTILISATEUR = @id
                    """, connection, transaction);
                update.Parameters.AddWithValue("maximum", MaximumFailedAttempts);
                update.Parameters.AddWithValue("id", userId);
                await update.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var token = CreateToken();
        var expiresAt = DateTimeOffset.UtcNow.Add(SessionLifetime);
        await using (var update = new NpgsqlCommand(
            """
            UPDATE UTILISATEUR
            SET NB_ECHECS_CONNEXION = 0, DATE_DERNIERE_CONNEXION = CURRENT_TIMESTAMP
            WHERE MATRICULE_UTILISATEUR = @id
            """, connection, transaction))
        {
            update.Parameters.AddWithValue("id", userId);
            await update.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var insert = new NpgsqlCommand(
            """
            INSERT INTO SESSION_API
                (HASH_JETON, MATRICULE_UTILISATEUR, DATE_EXPIRATION)
            VALUES (@hash, @userId, @expiresAt)
            """, connection, transaction))
        {
            insert.Parameters.AddWithValue("hash", HashToken(token));
            insert.Parameters.AddWithValue("userId", userId);
            insert.Parameters.AddWithValue("expiresAt", expiresAt);
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }

        var roleCodes = new List<string>();
        var permissionCodes = new List<string>();
        await using (var roles = new NpgsqlCommand(
            """
            SELECT r.CODE_ROLE
            FROM POSSEDER_ROLE ur
            JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
            WHERE ur.MATRICULE_UTILISATEUR = @userId
            ORDER BY r.CODE_ROLE
            """, connection, transaction))
        {
            roles.Parameters.AddWithValue("userId", userId);
            await using var roleReader = await roles.ExecuteReaderAsync(cancellationToken);
            while (await roleReader.ReadAsync(cancellationToken))
            {
                roleCodes.Add(roleReader.GetString(0));
            }
        }

        await using (var permissions = new NpgsqlCommand(
            """
            SELECT DISTINCT p.CODE_PERMISSION
            FROM POSSEDER_ROLE ur
            JOIN ACCORDER a ON a.NUMERO_ROLE = ur.NUMERO_ROLE
            JOIN PERMISSION p ON p.NUMERO_PERMISSION = a.NUMERO_PERMISSION
            WHERE ur.MATRICULE_UTILISATEUR = @userId
            ORDER BY p.CODE_PERMISSION
            """, connection, transaction))
        {
            permissions.Parameters.AddWithValue("userId", userId);
            await using var permissionReader = await permissions.ExecuteReaderAsync(cancellationToken);
            while (await permissionReader.ReadAsync(cancellationToken))
            {
                permissionCodes.Add(permissionReader.GetString(0));
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return new SessionResponse(
            token,
            "Bearer",
            expiresAt,
            new AuthenticatedUserResponse(
                userId, canonicalLogin, name, firstName, roleCodes, permissionCodes));
    }

    public async Task RevokeSessionAsync(string token, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "UPDATE SESSION_API SET EST_REVOQUEE = TRUE WHERE HASH_JETON = @hash",
            connection);
        command.Parameters.AddWithValue("hash", HashToken(token));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    internal static byte[] HashToken(string token) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(token));

    private static string CreateToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
