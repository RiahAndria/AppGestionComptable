using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public interface IUserService
{
    Task<UserResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserResponse>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken);
    Task<UserResponse> CreateAsync(
        CreateUserRequest request, bool isActive, CancellationToken cancellationToken);
    Task<UserResponse> UpdateAsync(
        int id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task<UserResponse> SetStatusAsync(
        int id, bool isActive, CancellationToken cancellationToken);
    Task<UserResponse> ActivateAsync(
        int id, ActivateUserRequest request, CancellationToken cancellationToken);
    Task<UserResponse> UnlockAsync(int id, CancellationToken cancellationToken);
    Task ChangePasswordAsync(
        int id,
        ChangePasswordRequest request,
        CancellationToken cancellationToken);
    Task ResetPasswordAsync(
        int id,
        ResetPasswordRequest request,
        CancellationToken cancellationToken);
    Task<UserResponse> RequestDeletionAsync(
        int id,
        string? currentPassword,
        CancellationToken cancellationToken);
    Task<UserResponse> AssignRolesAsync(
        int id, IReadOnlyList<int> roleIds, CancellationToken cancellationToken);
}
