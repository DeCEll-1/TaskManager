using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs.UserTasks;

public sealed record CreateTaskDto(
    string Title,
    string? Description,
    UserTaskPeriod Period,
    UserTaskStatus Status,
    DateTime StartDate);
