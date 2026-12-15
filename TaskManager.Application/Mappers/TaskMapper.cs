using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mappers;

public static class TaskMapper
{
    public static TaskDto ToDto(this UserTask task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Period,
            task.StartDate,
            task.CreatedAt,
            task.UpdatedAt);
}
