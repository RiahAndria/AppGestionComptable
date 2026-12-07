using System.Security.Claims;
using Stage.Backend.Contracts;
using Stage.Backend.Services;

namespace Stage.Backend.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        app.MapGet("/api/users/me", async (
            ClaimsPrincipal principal,
            IUserService users,
            CancellationToken cancellationToken) =>
        {
            if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(await users.GetByIdAsync(userId, cancellationToken));
        })
            .WithTags("Users")
            .WithName("GetCurrentUser")
            .WithSummary("Get the current user's account details")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .RequireAuthorization();

        app.MapGet("/api/users", async (
            string? search,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.GetAllAsync(search, cancellationToken)))
            .WithTags("Users")
            .WithName("ListUsers")
            .WithSummary("List users and their assigned roles")
            .WithDescription("Optionally filters users by login, name, email, phone or role using a contains search.")
            .Produces<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK)
            .RequireAuthorization("UserReaders");

        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization("Administrators");

        group.MapPost("/", async (
            CreateUserRequest request,
            IUserService users,
            CancellationToken cancellationToken) =>
        {
            var user = await users.CreateAsync(request, false, cancellationToken);
            return TypedResults.Created($"/api/users/{user.Id}", user);
        })
            .WithName("CreateUser")
            .WithSummary("Create an inactive user account")
            .WithDescription("Creates a user that remains inactive until explicitly activated.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();

        group.MapPut("/{id:int}", async (
            int id,
            UpdateUserRequest request,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.UpdateAsync(id, request, cancellationToken)))
            .WithName("UpdateUser")
            .WithSummary("Update user details and optionally reset the password")
            .WithDescription("Updates the account profile and hashes a new password if one is supplied.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();

        group.MapPatch("/{id:int}/status", async (
            int id,
            SetUserStatusRequest request,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.SetStatusAsync(id, request.IsActive, cancellationToken)))
            .WithName("SetUserStatus")
            .WithSummary("Activate or deactivate a user")
            .WithDescription("Activation also clears the failed sign-in counter; deactivation blocks sign-in.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/activate", async (
            int id,
            ActivateUserRequest request,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.ActivateAsync(id, request, cancellationToken)))
            .WithName("ActivateUser")
            .WithSummary("Review account details and roles, then activate a pending user")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();

        group.MapPost("/{id:int}/unlock", async (
            int id,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.UnlockAsync(id, cancellationToken)))
            .WithName("UnlockUser")
            .WithSummary("Clear failed sign-in attempts for a user")
            .WithDescription("Unlocks the account without changing its active or inactive status.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id:int}/roles", async (
            int id,
            AssignRolesRequest request,
            IUserService users,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await users.AssignRolesAsync(id, request.RoleIds, cancellationToken)))
            .WithName("AssignUserRoles")
            .WithSummary("Replace the roles assigned to a user")
            .WithDescription("Replaces all existing role assignments with the supplied role identifiers.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();
    }
}
