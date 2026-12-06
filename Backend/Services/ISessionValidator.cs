using System.Security.Claims;

namespace Stage.Backend.Services;

public interface ISessionValidator
{
    Task<ClaimsPrincipal?> ValidateAsync(string token, CancellationToken cancellationToken);
}
