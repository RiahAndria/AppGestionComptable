using Microsoft.AspNetCore.Mvc;
using Stage.Backend.Contracts;
using Stage.Backend.Services;

namespace Stage.Backend.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapGet("/registration-roles", async (
            IRoleService roles,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await roles.GetRegistrationRolesAsync(cancellationToken)))
            .WithName("ListRegistrationRoles")
            .WithSummary("List roles that may be requested during registration")
            .Produces<IReadOnlyList<RoleResponse>>(StatusCodes.Status200OK);

        group.MapPost("/login", async (
            LoginRequest request,
            IAuthService authService,
            CancellationToken cancellationToken) =>
        {
            var session = await authService.LoginAsync(request, cancellationToken);
            return session is null
                ? Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Authentication failed",
                    detail: "The credentials are invalid or the account is unavailable.")
                : Results.Ok(session);
        })
            .WithName("Login")
            .WithSummary("Sign in and create a revocable session")
            .WithDescription("Returns a bearer token only for active accounts that are not locked.")
            .Produces<SessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .RequireRateLimiting("authentication");

        group.MapPost("/register", async (
            CreateUserRequest request,
            IUserService userService,
            CancellationToken cancellationToken) =>
        {
            var user = await userService.CreateAsync(request, false, cancellationToken);
            return Results.Created(
                $"/api/users/{user.Id}",
                new RegistrationResponse(user.Id, user.Login, "pending_activation"));
        })
            .WithName("Register")
            .WithSummary("Register an account pending administrator activation")
            .WithDescription("Creates an inactive account with one existing business role; an administrator must activate it before sign-in.")
            .Produces<RegistrationResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem()
            .RequireRateLimiting("authentication");

        group.MapPost("/logout", async (
            HttpContext context,
            IAuthService authService,
            CancellationToken cancellationToken) =>
        {
            var token = context.Request.Headers.Authorization.ToString()["Bearer ".Length..].Trim();
            await authService.RevokeSessionAsync(token, cancellationToken);
            return Results.NoContent();
        })
            .WithName("Logout")
            .WithSummary("Revoke the current bearer session")
            .WithDescription("Revokes this token immediately; it cannot be used for subsequent requests.")
            .Produces(StatusCodes.Status204NoContent)
            .RequireAuthorization();
    }
}
