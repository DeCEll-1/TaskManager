using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;
using TaskManager.Application.Constants.Services;
using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Application.Interfaces.Services;
using TaskManager.Application.Mappers;
using TaskManager.Application.Results;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public sealed class UserTaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly TaskReportCalculator _reportCalculator;

    public UserTaskService(
        ITaskRepository taskRepository,
        TaskReportCalculator reportCalculator)
    {
        _taskRepository = taskRepository;
        _reportCalculator = reportCalculator;
    }

    public async Task<Result<TaskDto>> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var task = new UserTask(
            userId,
            request.Title,
            request.Description,
            request.Status,
            request.Period,
            request.StartDate);

        await _taskRepository.AddAsync(task, ct);
        return Result<TaskDto>.Success(task.ToDto());
    }

    public async Task<Result<TaskDto>> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        Result<UserTask> taskResult = await GetOwnedTaskAsync(userId, taskId, ct);
        if (taskResult.IsFailure)
            return Result<TaskDto>.Failure(taskResult.Error);

        return Result<TaskDto>.Success(taskResult.Value.ToDto());
    }

    public async Task<Result<PagedResultDto<TaskDto>>> GetPagedAsync(
        Guid userId,
        TaskFilterDto filter,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(filter);

        int pageNumber = filter.PageNumber < 1 ? UserTaskServiceConstants.DefaultPageNumber : filter.PageNumber;
        int pageSize = Math.Clamp(
            filter.PageSize,
            UserTaskServiceConstants.MinPageSize,
            UserTaskServiceConstants.MaxPageSize);

        var items = await _taskRepository.GetFilteredAsync(
            userId,
            filter.Period,
            filter.Status,
            filter.StartDateFrom,
            filter.StartDateTo,
            pageNumber,
            pageSize,
            ct);

        int totalCount = await _taskRepository.CountFilteredAsync(
            userId,
            filter.Period,
            filter.Status,
            filter.StartDateFrom,
            filter.StartDateTo,
            ct);

        int totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        var mappedItems = items.Select(task => task.ToDto()).ToList();

        return Result<PagedResultDto<TaskDto>>.Success(new PagedResultDto<TaskDto>(
            mappedItems,
            pageNumber,
            pageSize,
            totalCount,
            totalPages));
    }

    public async Task<Result<TaskDto>> UpdateAsync(
        Guid userId,
        Guid taskId,
        UpdateTaskDto request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        Result<UserTask> taskResult = await GetOwnedTaskAsync(userId, taskId, ct);
        if (taskResult.IsFailure)
            return Result<TaskDto>.Failure(taskResult.Error);

        UserTask task = taskResult.Value;
        task.Update(
            request.Title,
            request.Description,
            request.Status,
            request.Period,
            request.StartDate);

        await _taskRepository.UpdateAsync(task, ct);
        return Result<TaskDto>.Success(task.ToDto());
    }

    public async Task<Result> DeleteAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        Result<UserTask> taskResult = await GetOwnedTaskAsync(userId, taskId, ct);
        if (taskResult.IsFailure)
            return Result.Failure(taskResult.Error);


        UserTask task = taskResult.Value;
        task.SetDeleted(true);
        await _taskRepository.UpdateAsync(task, ct);

        return Result.Success();
    }

    public async Task<Result<TaskReportDto>> GetReportAsync(
        Guid userId,
        UserTaskPeriod period,
        CancellationToken ct)
    {
        var tasks = await _taskRepository.GetByUserAndPeriodAsync(userId, period, ct);
        TaskReportDto report = _reportCalculator.Calculate(period, tasks);
        return Result<TaskReportDto>.Success(report);
    }

    private async Task<Result<UserTask>> GetOwnedTaskAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, ct);

        if (task is null || task.IsDeleted)
            return Result<UserTask>.Failure(
                Error.NotFound(TaskServiceErrorCodes.NotFound, TaskServiceErrorMessages.NotFound));

        if (task.UserId != userId)
            return Result<UserTask>.Failure(
                Error.Forbidden(TaskServiceErrorCodes.Forbidden, TaskServiceErrorMessages.Forbidden));

        return Result<UserTask>.Success(task);
    }
}
