using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public interface IRoleService
{
    Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RoleResponse>> GetRegistrationRolesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PermissionResponse>> GetPermissionsAsync(CancellationToken cancellationToken);
    Task<RoleResponse> CreateAsync(SaveRoleRequest request, CancellationToken cancellationToken);
    Task<RoleResponse> UpdateAsync(int id, SaveRoleRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
