using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public interface IAuthService
{
    Task<SessionResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task RevokeSessionAsync(string token, CancellationToken cancellationToken);
}
