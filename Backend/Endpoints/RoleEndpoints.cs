using Stage.Backend.Contracts;
using Stage.Backend.Services;

namespace Stage.Backend.Endpoints;

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/roles", async (
            IRoleService roles,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await roles.GetAllAsync(cancellationToken)))
            .WithTags("Roles")
            .WithName("ListRoles")
            .WithSummary("List roles available for assignment")
            .WithDescription("Returns the role identifiers and labels accepted by the user role-assignment endpoint.")
            .Produces<IReadOnlyList<RoleResponse>>(StatusCodes.Status200OK)
            .RequireAuthorization("Administrators");
    }
}
