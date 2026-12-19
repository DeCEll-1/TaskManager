using NSubstitute;
using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;
using TaskManager.Application.Constants.Services;
using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Application.Results;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Application.Tests.Services;

public sealed class UserTaskServiceTests
{
    private readonly ITaskRepository _taskRepository = Substitute.For<ITaskRepository>();
    private readonly TaskReportCalculator _reportCalculator = new();
    private readonly UserTaskService _userTaskService;

    public UserTaskServiceTests()
    {
        _userTaskService = new UserTaskService(_taskRepository, _reportCalculator);
    }

    [Fact]
    public async Task CreateAsync_NormalizesFieldsAndPersistsTask()
    {
        Guid userId = Guid.NewGuid();
        DateTime startDate = new(2026, 12, 19, 0, 0, 0, DateTimeKind.Utc);
        CreateTaskDto request = new(
            "  Ship release  ",
            "   ",
            UserTaskPeriod.Weekly,
            UserTaskStatus.Pending,
            startDate);

        UserTask? captured = null;
        await _taskRepository.AddAsync(
            Arg.Do<UserTask>(t => captured = t),
            Arg.Any<CancellationToken>());

        Result<TaskDto> result = await _userTaskService.CreateAsync(userId, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(captured);
        Assert.Equal(userId, captured!.UserId);
        Assert.Equal("Ship release", captured.Title);
        Assert.Null(captured.Description);
        Assert.Equal("Ship release", result.Value.Title);
        Assert.Null(result.Value.Description);
        await _taskRepository.Received(1).AddAsync(Arg.Any<UserTask>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenTitleInvalid_ThrowsDomainExceptionWithoutPersisting()
    {
        Guid userId = Guid.NewGuid();
        CreateTaskDto request = new(
            "   ",
            null,
            UserTaskPeriod.Daily,
            UserTaskStatus.Pending,
            DateTime.UtcNow);

        await Assert.ThrowsAsync<InvalidUserTaskException>(() =>
            _userTaskService.CreateAsync(userId, request, CancellationToken.None));

        await _taskRepository.DidNotReceive().AddAsync(Arg.Any<UserTask>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskMissing_ReturnsNotFound()
    {
        Guid userId = Guid.NewGuid();
        Guid taskId = Guid.NewGuid();

        _taskRepository.GetByIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns((UserTask?)null);

        Result<TaskDto> result = await _userTaskService.GetByIdAsync(userId, taskId, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal(TaskServiceErrorCodes.NotFound, result.Error.Code);
        Assert.Equal(TaskServiceErrorMessages.NotFound, result.Error.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskSoftDeleted_ReturnsNotFound()
    {
        Guid userId = Guid.NewGuid();
        UserTask task = CreateValidTask(userId);
        task.SetDeleted(true);

        _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(task);

        Result<TaskDto> result = await _userTaskService.GetByIdAsync(userId, task.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal(TaskServiceErrorCodes.NotFound, result.Error.Code);
        Assert.Equal(TaskServiceErrorMessages.NotFound, result.Error.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwnedByAnotherUser_ReturnsForbidden()
    {
        Guid ownerId = Guid.NewGuid();
        Guid callerId = Guid.NewGuid();
        UserTask task = CreateValidTask(ownerId, title: "Secret task");

        _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(task);

        Result<TaskDto> result = await _userTaskService.GetByIdAsync(callerId, task.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Forbidden, result.Error.Type);
        Assert.Equal(TaskServiceErrorCodes.Forbidden, result.Error.Code);
        Assert.Equal(TaskServiceErrorMessages.Forbidden, result.Error.Message);
    }

    [Fact]
    public async Task UpdateAsync_WhenOwnedByAnotherUser_ReturnsForbiddenAndDoesNotPersist()
    {
        Guid ownerId = Guid.NewGuid();
        Guid callerId = Guid.NewGuid();
        const string taskTitle = "Original task";
        UserTask task = CreateValidTask(ownerId, taskTitle);
        UpdateTaskDto request = new("Modified", "desc", UserTaskStatus.Completed, UserTaskPeriod.Daily, DateTime.UtcNow);

        _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(task);

        Result<TaskDto> result = await _userTaskService.UpdateAsync(callerId, task.Id, request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Forbidden, result.Error.Type);
        Assert.Equal(TaskServiceErrorCodes.Forbidden, result.Error.Code);
        Assert.Equal(TaskServiceErrorMessages.Forbidden, result.Error.Message);
        Assert.Equal(taskTitle, task.Title);
        await _taskRepository.DidNotReceive().UpdateAsync(Arg.Any<UserTask>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenOwned_UpdatesEntityAndPersists()
    {
        Guid userId = Guid.NewGuid();
        UserTask task = CreateValidTask(userId, title: "Draft task");
        DateTime nextDate = new(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);
        UpdateTaskDto request = new("  Done  ", "  notes  ", UserTaskStatus.Completed, UserTaskPeriod.Monthly, nextDate);

        _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(task);

        Result<TaskDto> result = await _userTaskService.UpdateAsync(userId, task.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Done", result.Value.Title);
        Assert.Equal("notes", result.Value.Description);
        Assert.Equal(UserTaskStatus.Completed, result.Value.Status);
        Assert.Equal(UserTaskPeriod.Monthly, result.Value.Period);
        await _taskRepository.Received(1).UpdateAsync(task, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenOwned_SoftDeletesAndPersists()
    {
        Guid userId = Guid.NewGuid();
        UserTask task = CreateValidTask(userId);

        _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>())
            .Returns(task);

        Result result = await _userTaskService.DeleteAsync(userId, task.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(task.IsDeleted);
        await _taskRepository.Received(1).UpdateAsync(task, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPagedAsync_ClampsPageSizeAndComputesTotalPages()
    {
        Guid userId = Guid.NewGuid();
        UserTask task = CreateValidTask(userId);
        TaskFilterDto filter = new(
            Period: UserTaskPeriod.Daily,
            Status: null,
            StartDateFrom: null,
            StartDateTo: null,
            PageNumber: 0,
            PageSize: UserTaskServiceConstants.MaxPageSize + 10);

        _taskRepository.GetFilteredAsync(
                userId,
                UserTaskPeriod.Daily,
                null,
                null,
                null,
                UserTaskServiceConstants.DefaultPageNumber,
                UserTaskServiceConstants.MaxPageSize,
                Arg.Any<CancellationToken>())
            .Returns([task]);

        _taskRepository.CountFilteredAsync(
                userId,
                UserTaskPeriod.Daily,
                null,
                null,
                null,
                Arg.Any<CancellationToken>())
            .Returns(UserTaskServiceConstants.MaxPageSize + 1);

        Result<PagedResultDto<TaskDto>> result = await _userTaskService.GetPagedAsync(userId, filter, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(UserTaskServiceConstants.DefaultPageNumber, result.Value.PageNumber);
        Assert.Equal(UserTaskServiceConstants.MaxPageSize, result.Value.PageSize);
        Assert.Equal(2, result.Value.TotalPages);
        Assert.Single(result.Value.Items);
    }

    private static UserTask CreateValidTask(Guid userId, string title = "Task item") =>
        new(
            userId,
            title,
            "Description",
            UserTaskStatus.Pending,
            UserTaskPeriod.Daily,
            new DateTime(2026, 12, 19, 0, 0, 0, DateTimeKind.Utc));
}
