using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs.UserTasks;

public sealed record TaskReportDto(
    UserTaskPeriod Period,
    int TotalCount,
    int CompletedCount,
    int PendingCount,
    double CompletionRate);
