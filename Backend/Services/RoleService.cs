using Npgsql;
using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public sealed class RoleService(NpgsqlDataSource dataSource) : IRoleService
{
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
}
