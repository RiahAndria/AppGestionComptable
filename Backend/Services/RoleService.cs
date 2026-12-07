using Npgsql;
using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public sealed class RoleService(NpgsqlDataSource dataSource) : IRoleService
{
    private static readonly HashSet<string> SystemRoleCodes = new(
        ["ADMIN", "CHEF_COMPTABLE", "COMPTABLE", "AGENT_FACTURATION", "TRESORIER", "DIRECTION", "AUDITEUR"],
        StringComparer.Ordinal);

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
            SELECT r.NUMERO_ROLE, r.CODE_ROLE, r.LIBELLE_ROLE, r.DESCRIPTION_ROLE,
                   ARRAY(
                       SELECT p.CODE_PERMISSION
                       FROM ACCORDER a
                       JOIN PERMISSION p ON p.NUMERO_PERMISSION = a.NUMERO_PERMISSION
                       WHERE a.NUMERO_ROLE = r.NUMERO_ROLE
                       ORDER BY p.MODULE, p.CODE_PERMISSION
                   ) AS PERMISSIONS,
                   (SELECT COUNT(*) FROM POSSEDER_ROLE ur WHERE ur.NUMERO_ROLE = r.NUMERO_ROLE)
                       AS ASSIGNED_USER_COUNT
            FROM ROLE r
            ORDER BY r.CODE_ROLE
            """, connection);
        var roles = new List<RoleResponse>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            roles.Add(new RoleResponse(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetFieldValue<string[]>(4),
                checked((int)reader.GetInt64(5)),
                IsSystemRole(reader.GetString(1))));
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

    public async Task<IReadOnlyList<PermissionResponse>> GetPermissionsAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT CODE_PERMISSION, MODULE, ACTION, LIBELLE_PERMISSION
            FROM PERMISSION
            ORDER BY MODULE, CODE_PERMISSION
            """, connection);
        var permissions = new List<PermissionResponse>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            permissions.Add(new PermissionResponse(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)));
        }

        return permissions;
    }

    public async Task<RoleResponse> CreateAsync(
        SaveRoleRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (IsSystemRole(code))
        {
            throw new ArgumentException("Ce code de rôle est réservé aux rôles système.");
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO ROLE (CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE)
            VALUES (@code, @label, @description)
            RETURNING NUMERO_ROLE
            """, connection, transaction);
        command.Parameters.AddWithValue("code", code);
        command.Parameters.AddWithValue("label", request.Label.Trim());
        command.Parameters.AddWithValue("description", (object?)request.Description?.Trim() ?? DBNull.Value);
        var id = (int)(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("Le rôle n’a pas été créé."));
        await ReplacePermissionsAsync(connection, transaction, id, request.PermissionCodes, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<RoleResponse> UpdateAsync(
        int id,
        SaveRoleRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string currentCode;
        await using (var read = new NpgsqlCommand(
            "SELECT CODE_ROLE FROM ROLE WHERE NUMERO_ROLE = @id FOR UPDATE",
            connection,
            transaction))
        {
            read.Parameters.AddWithValue("id", id);
            currentCode = await read.ExecuteScalarAsync(cancellationToken) as string
                ?? throw new KeyNotFoundException();
        }

        if ((IsSystemRole(currentCode) && !string.Equals(currentCode, code, StringComparison.Ordinal))
            || (!IsSystemRole(currentCode) && IsSystemRole(code)))
        {
            throw new ArgumentException("Le code d’un rôle système est réservé et ne peut pas être attribué.");
        }

        await using (var update = new NpgsqlCommand(
            """
            UPDATE ROLE
            SET CODE_ROLE = @code, LIBELLE_ROLE = @label, DESCRIPTION_ROLE = @description
            WHERE NUMERO_ROLE = @id
            """, connection, transaction))
        {
            update.Parameters.AddWithValue("id", id);
            update.Parameters.AddWithValue("code", code);
            update.Parameters.AddWithValue("label", request.Label.Trim());
            update.Parameters.AddWithValue("description", (object?)request.Description?.Trim() ?? DBNull.Value);
            await update.ExecuteNonQueryAsync(cancellationToken);
        }

        await ReplacePermissionsAsync(connection, transaction, id, request.PermissionCodes, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        string code;
        await using (var read = new NpgsqlCommand(
            "SELECT CODE_ROLE FROM ROLE WHERE NUMERO_ROLE = @id FOR UPDATE",
            connection,
            transaction))
        {
            read.Parameters.AddWithValue("id", id);
            code = await read.ExecuteScalarAsync(cancellationToken) as string
                ?? throw new KeyNotFoundException();
        }

        if (IsSystemRole(code))
        {
            throw new InvalidOperationException("Un rôle système ne peut pas être supprimé.");
        }

        await using (var count = new NpgsqlCommand(
            "SELECT COUNT(*) FROM POSSEDER_ROLE WHERE NUMERO_ROLE = @id",
            connection,
            transaction))
        {
            count.Parameters.AddWithValue("id", id);
            if ((long)(await count.ExecuteScalarAsync(cancellationToken) ?? 0L) > 0)
            {
                throw new InvalidOperationException(
                    "Ce rôle ne peut pas être supprimé car il est attribué à au moins un utilisateur.");
            }
        }

        await using (var delete = new NpgsqlCommand(
            "DELETE FROM ROLE WHERE NUMERO_ROLE = @id",
            connection,
            transaction))
        {
            delete.Parameters.AddWithValue("id", id);
            await delete.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<RoleResponse> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        (await GetAllAsync(cancellationToken)).FirstOrDefault(role => role.Id == id)
        ?? throw new KeyNotFoundException();

    private static async Task ReplacePermissionsAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int roleId,
        IReadOnlyList<string> permissionCodes,
        CancellationToken cancellationToken)
    {
        var codes = permissionCodes
            .Select(code => code.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        await using (var validate = new NpgsqlCommand(
            "SELECT COUNT(*) FROM PERMISSION WHERE CODE_PERMISSION = ANY(@codes)",
            connection,
            transaction))
        {
            validate.Parameters.AddWithValue("codes", codes);
            var count = (long)(await validate.ExecuteScalarAsync(cancellationToken) ?? 0L);
            if (count != codes.Length)
            {
                throw new ArgumentException("Un ou plusieurs codes de permission n’existent pas.");
            }
        }

        await using (var remove = new NpgsqlCommand(
            "DELETE FROM ACCORDER WHERE NUMERO_ROLE = @roleId",
            connection,
            transaction))
        {
            remove.Parameters.AddWithValue("roleId", roleId);
            await remove.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var add = new NpgsqlCommand(
            """
            INSERT INTO ACCORDER (NUMERO_ROLE, NUMERO_PERMISSION)
            SELECT @roleId, NUMERO_PERMISSION
            FROM PERMISSION
            WHERE CODE_PERMISSION = ANY(@codes)
            """, connection, transaction);
        add.Parameters.AddWithValue("roleId", roleId);
        add.Parameters.AddWithValue("codes", codes);
        await add.ExecuteNonQueryAsync(cancellationToken);
    }

    private static bool IsSystemRole(string code) => SystemRoleCodes.Contains(code);
}
