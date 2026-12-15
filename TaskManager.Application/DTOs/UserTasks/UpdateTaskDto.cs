using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs.UserTasks;

public sealed record UpdateTaskDto(
    string Title,
    string? Description,
    UserTaskStatus Status,
    UserTaskPeriod Period,
    DateTime StartDate);
