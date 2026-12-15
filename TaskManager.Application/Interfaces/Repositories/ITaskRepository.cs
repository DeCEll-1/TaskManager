using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces.Repositories;

public interface ITaskRepository
{
    Task<UserTask?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<UserTask>> GetFilteredAsync(
        Guid userId,
        UserTaskPeriod? period,
        UserTaskStatus? status,
        DateTime? startFrom,
        DateTime? startTo,
        int pageNumber,
        int pageSize,
        CancellationToken ct);
    Task<int> CountFilteredAsync(
        Guid userId,
        UserTaskPeriod? period,
        UserTaskStatus? status,
        DateTime? startFrom,
        DateTime? startTo,
        CancellationToken ct);
    Task<IReadOnlyList<UserTask>> GetByUserAndPeriodAsync(
        Guid userId,
        UserTaskPeriod period,
        CancellationToken ct);
    Task AddAsync(UserTask task, CancellationToken ct);
    Task UpdateAsync(UserTask task, CancellationToken ct);
}
