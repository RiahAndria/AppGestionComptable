using System.Security.Claims;
using Npgsql;
using Stage.Backend.Security;

namespace Stage.Backend.Services;

public sealed class SessionValidator(NpgsqlDataSource dataSource) : ISessionValidator
{
    private const int MaximumFailedAttempts = 5;

    public async Task<ClaimsPrincipal?> ValidateAsync(
        string token,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT u.MATRICULE_UTILISATEUR, u.LOGIN
            FROM SESSION_API s
            JOIN UTILISATEUR u ON u.MATRICULE_UTILISATEUR = s.MATRICULE_UTILISATEUR
            WHERE s.HASH_JETON = @hash
              AND s.EST_REVOQUEE = FALSE
              AND s.DATE_EXPIRATION > CURRENT_TIMESTAMP
              AND u.EST_ACTIF = TRUE
              AND u.NB_ECHECS_CONNEXION < @maximum
            """, connection);
        command.Parameters.AddWithValue("hash", AuthService.HashToken(token));
        command.Parameters.AddWithValue("maximum", MaximumFailedAttempts);

        int userId;
        string login;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            userId = reader.GetInt32(0);
            login = reader.GetString(1);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, login)
        };

        await using (var roles = new NpgsqlCommand(
            """
            SELECT r.CODE_ROLE
            FROM POSSEDER_ROLE ur
            JOIN ROLE r ON r.NUMERO_ROLE = ur.NUMERO_ROLE
            WHERE ur.MATRICULE_UTILISATEUR = @userId
            """, connection))
        {
            roles.Parameters.AddWithValue("userId", userId);
            await using var reader = await roles.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                claims.Add(new Claim(ClaimTypes.Role, reader.GetString(0)));
            }
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, SessionAuthenticationHandler.SchemeName));
    }
}
