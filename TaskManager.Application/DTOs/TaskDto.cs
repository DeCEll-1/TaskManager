using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    UserTaskStatus Status,
    UserTaskPeriod Period,
    DateTime StartDate,
    DateTime CreatedAt,
    DateTime UpdatedAt);
