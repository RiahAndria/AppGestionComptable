using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Stage.Backend.Contracts;
using Stage.Backend.Services;

namespace Stage.Backend.Endpoints;

public static class AccountingExerciseEndpoints
{
    public static void MapAccountingExerciseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/accounting/exercises")
            .WithTags("Accounting exercises")
            .RequireAuthorization();

        group.MapGet("", async (
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await exercises.GetAllAsync(cancellationToken)))
            .WithName("ListAccountingExercises")
            .WithSummary("List accounting exercises and their monthly periods")
            .Produces<IReadOnlyList<AccountingExerciseResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async Task<Results<Ok<AccountingExerciseResponse>, NotFound>> (
            int id,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
        {
            var exercise = await exercises.GetByIdAsync(id, cancellationToken);
            return exercise is null ? TypedResults.NotFound() : TypedResults.Ok(exercise);
        })
            .WithName("GetAccountingExercise")
            .WithSummary("Get an accounting exercise and its periods")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", async (
            CreateAccountingExerciseRequest request,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
        {
            var created = await exercises.CreateAsync(request, cancellationToken);
            return TypedResults.Created($"/api/accounting/exercises/{created.Id}", created);
        })
            .WithName("CreateAccountingExercise")
            .WithSummary("Create an accounting exercise with generated monthly periods")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem()
            .RequireAuthorization("FiscalPeriodManagers");

        group.MapPost("/{id:int}/periods/close-past", async (
            int id,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await exercises.ClosePastPeriodsAsync(id, cancellationToken)))
            .WithName("ClosePastAccountingPeriods")
            .WithSummary("Close all open periods ending before today")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization("FiscalPeriodManagers");

        group.MapPost("/{id:int}/close", async (
            int id,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await exercises.CloseAsync(id, cancellationToken)))
            .WithName("CloseAccountingExercise")
            .WithSummary("Close an exercise when no provisional entries remain")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization("FiscalPeriodManagers");

        group.MapPost("/{id:int}/lock", async (
            int id,
            ClaimsPrincipal principal,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
        {
            if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(await exercises.LockAsync(id, userId, cancellationToken));
        })
            .WithName("LockAccountingExercise")
            .WithSummary("Lock a closed exercise against any further modification")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization("FiscalPeriodManagers");

        group.MapPatch("/{id:int}/periods/{periodId:int}", async (
            int id,
            int periodId,
            SetAccountingPeriodStatusRequest request,
            IAccountingExerciseService exercises,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await exercises.SetPeriodStatusAsync(
                    id, periodId, request.IsOpen, cancellationToken)))
            .WithName("SetAccountingPeriodStatus")
            .WithSummary("Open or close a monthly period in an open exercise")
            .Produces<AccountingExerciseResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem()
            .RequireAuthorization("FiscalPeriodManagers");
    }
}
