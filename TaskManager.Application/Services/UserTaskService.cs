using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;
using TaskManager.Application.Constants.Services;
using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Application.Interfaces.Services;
using TaskManager.Application.Mappers;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public sealed class UserTaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITaskReportCalculator _reportCalculator;

    public UserTaskService(
        ITaskRepository taskRepository,
        ITaskReportCalculator reportCalculator)
    {
        _taskRepository = taskRepository;
        _reportCalculator = reportCalculator;
    }

    public async Task<TaskDto> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken ct)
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
        return task.ToDto();
    }

    public async Task<TaskDto> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, ct);
        return task.ToDto();
    }

    public async Task<PagedResultDto<TaskDto>> GetPagedAsync(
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

        // this total count is the total count of the whole filter querry,
        // as oppose to the items which is just paged items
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

        return new PagedResultDto<TaskDto>(
            mappedItems,
            pageNumber,
            pageSize,
            totalCount,
            totalPages);
    }

    public async Task<TaskDto> UpdateAsync(
        Guid userId,
        Guid taskId,
        UpdateTaskDto request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var task = await GetOwnedTaskAsync(userId, taskId, ct);

        task.Update(
            request.Title,
            request.Description,
            request.Status,
            request.Period,
            request.StartDate);

        await _taskRepository.UpdateAsync(task, ct);
        return task.ToDto();
    }

    public async Task DeleteAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, ct);

        task.SetDeleted(true);
        await _taskRepository.UpdateAsync(task, ct);
    }

    public async Task<TaskReportDto> GetReportAsync(
        Guid userId,
        UserTaskPeriod period,
        CancellationToken ct)
    {
        var tasks = await _taskRepository.GetByUserAndPeriodAsync(userId, period, ct);
        return _reportCalculator.Calculate(period, tasks);
    }

    private async Task<UserTask> GetOwnedTaskAsync(Guid userId, Guid taskId, CancellationToken ct)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, ct);

        if (task is null || task.IsDeleted)
            throw new NotFoundException(TaskServiceErrorCodes.NotFound, TaskServiceErrorMessages.NotFound);

        if (task.UserId != userId)
            throw new ForbiddenException(TaskServiceErrorCodes.Forbidden, TaskServiceErrorMessages.Forbidden);

        return task;
    }
}
