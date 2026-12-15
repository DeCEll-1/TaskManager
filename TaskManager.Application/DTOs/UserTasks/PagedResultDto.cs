namespace TaskManager.Application.DTOs.UserTasks;

public sealed record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages);
