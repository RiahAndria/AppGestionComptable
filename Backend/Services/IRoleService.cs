using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public interface IRoleService
{
    Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RoleResponse>> GetRegistrationRolesAsync(CancellationToken cancellationToken);
}
