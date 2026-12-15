using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs.UserTasks;

public sealed record TaskFilterDto(
    UserTaskPeriod? Period = null,
    UserTaskStatus? Status = null,
    DateTime? StartDateFrom = null,
    DateTime? StartDateTo = null,
    int PageNumber = 1,
    int PageSize = 10);
