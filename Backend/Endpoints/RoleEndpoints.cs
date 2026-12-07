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
            .RequireAuthorization("RoleReaders");

        var group = app.MapGroup("/api/roles")
            .WithTags("Roles")
            .RequireAuthorization("RoleManagers");

        group.MapGet("/permissions", async (
            IRoleService roles,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await roles.GetPermissionsAsync(cancellationToken)))
            .WithName("ListPermissions")
            .WithSummary("List permissions that can be assigned to roles")
            .Produces<IReadOnlyList<PermissionResponse>>(StatusCodes.Status200OK);

        group.MapPost("/", async (
            SaveRoleRequest request,
            IRoleService roles,
            CancellationToken cancellationToken) =>
                TypedResults.Created("/api/roles", await roles.CreateAsync(request, cancellationToken)))
            .WithName("CreateRole")
            .WithSummary("Create a role with its permissions")
            .Produces<RoleResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:int}", async (
            int id,
            SaveRoleRequest request,
            IRoleService roles,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await roles.UpdateAsync(id, request, cancellationToken)))
            .WithName("UpdateRole")
            .WithSummary("Update a role and replace its permissions")
            .Produces<RoleResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();

        group.MapDelete("/{id:int}", async (
            int id,
            IRoleService roles,
            CancellationToken cancellationToken) =>
        {
            await roles.DeleteAsync(id, cancellationToken);
            return TypedResults.NoContent();
        })
            .WithName("DeleteRole")
            .WithSummary("Delete a role that is not assigned to a user")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
