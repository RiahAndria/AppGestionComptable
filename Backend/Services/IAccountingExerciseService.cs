using Stage.Backend.Contracts;

namespace Stage.Backend.Services;

public interface IAccountingExerciseService
{
    Task<IReadOnlyList<AccountingExerciseResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<AccountingExerciseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<AccountingExerciseResponse> CreateAsync(
        CreateAccountingExerciseRequest request,
        CancellationToken cancellationToken);
    Task<AccountingExerciseResponse> CloseAsync(int id, CancellationToken cancellationToken);
    Task<AccountingExerciseResponse> ClosePastPeriodsAsync(int id, CancellationToken cancellationToken);
    Task<AccountingExerciseResponse> LockAsync(
        int id,
        int userId,
        CancellationToken cancellationToken);
    Task<AccountingExerciseResponse> SetPeriodStatusAsync(
        int exerciseId,
        int periodId,
        bool isOpen,
        CancellationToken cancellationToken);
}
