using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Results;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces.Services;

public interface ITaskService
{
    Task<Result<TaskDto>> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken ct);
    Task<Result<TaskDto>> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct);
    Task<Result<PagedResultDto<TaskDto>>> GetPagedAsync(Guid userId, TaskFilterDto filter, CancellationToken ct);
    Task<Result<TaskDto>> UpdateAsync(Guid userId, Guid taskId, UpdateTaskDto request, CancellationToken ct);
    Task<Result> DeleteAsync(Guid userId, Guid taskId, CancellationToken ct);
    Task<Result<TaskReportDto>> GetReportAsync(Guid userId, UserTaskPeriod period, CancellationToken ct);
}
