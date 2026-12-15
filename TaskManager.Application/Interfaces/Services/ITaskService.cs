using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces.Services;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken ct);
    Task<TaskDto> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct);
    Task<PagedResultDto<TaskDto>> GetPagedAsync(Guid userId, TaskFilterDto filter, CancellationToken ct);
    Task<TaskDto> UpdateAsync(Guid userId, Guid taskId, UpdateTaskDto request, CancellationToken ct);
    Task DeleteAsync(Guid userId, Guid taskId, CancellationToken ct);
    Task<TaskReportDto> GetReportAsync(Guid userId, UserTaskPeriod period, CancellationToken ct);
}
