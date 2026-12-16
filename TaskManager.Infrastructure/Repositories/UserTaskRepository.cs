using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public sealed class UserTaskRepository : ITaskRepository
{
    private readonly TaskManagerDbContext _dbContext;

    public UserTaskRepository(TaskManagerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserTask?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _dbContext.UserTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<UserTask>> GetFilteredAsync(
        Guid userId,
        UserTaskPeriod? period,
        UserTaskStatus? status,
        DateTime? startFrom,
        DateTime? startTo,
        int pageNumber,
        int pageSize,
        CancellationToken ct)
    {
        int skip = (pageNumber - 1) * pageSize;

        return await BuildFilteredQuery(userId, period, status, startFrom, startTo)
            .AsNoTracking()
            .OrderByDescending(x => x.StartDate)
            .ThenByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> CountFilteredAsync(
        Guid userId,
        UserTaskPeriod? period,
        UserTaskStatus? status,
        DateTime? startFrom,
        DateTime? startTo,
        CancellationToken ct)
    {
        return await BuildFilteredQuery(userId, period, status, startFrom, startTo)
            .AsNoTracking()
            .CountAsync(ct);
    }

    public async Task<IReadOnlyList<UserTask>> GetByUserAndPeriodAsync(
        Guid userId,
        UserTaskPeriod period,
        CancellationToken ct)
    {
        return await _dbContext.UserTasks
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Period == period)
            .ToListAsync(ct);
    }

    public async Task AddAsync(UserTask task, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(task);

        await _dbContext.UserTasks.AddAsync(task, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(UserTask task, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(task);

        _dbContext.UserTasks.Update(task);
        await _dbContext.SaveChangesAsync(ct);
    }

    private IQueryable<UserTask> BuildFilteredQuery(
        Guid userId,
        UserTaskPeriod? period,
        UserTaskStatus? status,
        DateTime? startFrom,
        DateTime? startTo)
    {
        IQueryable<UserTask> query = _dbContext.UserTasks
            .Where(x => x.UserId == userId);

        if (period.HasValue)
        {
            query = query.Where(x => x.Period == period.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (startFrom.HasValue)
        {
            DateTime normalizedFrom = NormalizeUtc(startFrom.Value);
            query = query.Where(x => x.StartDate >= normalizedFrom);
        }

        if (startTo.HasValue)
        {
            DateTime normalizedTo = NormalizeUtc(startTo.Value);
            query = query.Where(x => x.StartDate <= normalizedTo);
        }

        return query;
    }

    private static DateTime NormalizeUtc(DateTime dateTime) =>
        // TODO: this does not abide the domain, probably implement a normalise date method to domain
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
}
