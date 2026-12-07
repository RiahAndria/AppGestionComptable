using Npgsql;
using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public sealed class RoleService(NpgsqlDataSource dataSource) : IRoleService
{
    public static async Task SeedDefaultsAsync(
        NpgsqlDataSource dataSource,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO ROLE (CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE)
            VALUES
                ('ADMIN', 'Administrateur', 'Accès complet à la gestion des comptes et des rôles'),
                ('CHEF_COMPTABLE', 'Chef comptable', 'Gestion comptable et supervision financière'),
                ('COMPTABLE', 'Comptable', 'Gestion comptable et suivi des opérations'),
                ('AGENT_FACTURATION', 'Agent de facturation', 'Gestion des tiers et de la facturation'),
                ('TRESORIER', 'Trésorier', 'Gestion de la trésorerie et des règlements'),
                ('DIRECTION', 'Direction', 'Consultation des indicateurs et états de gestion'),
                ('AUDITEUR', 'Auditeur', 'Consultation des données et du journal d’audit')
            ON CONFLICT (CODE_ROLE) DO NOTHING
            """, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT NUMERO_ROLE, CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE
            FROM ROLE
            ORDER BY CODE_ROLE
            """, connection);
        var roles = new List<RoleResponse>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            roles.Add(new RoleResponse(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3)));
        }

        return roles;
    }

    public async Task<IReadOnlyList<RoleResponse>> GetRegistrationRolesAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT NUMERO_ROLE, CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE
            FROM ROLE
            WHERE CODE_ROLE = ANY(@roleCodes)
            ORDER BY CODE_ROLE
            """, connection);
        command.Parameters.AddWithValue("roleCodes", RoleCatalog.RegistrationRoleCodes);
        var roles = new List<RoleResponse>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            roles.Add(new RoleResponse(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3)));
        }

        return roles;
    }
}
