using TaskManager.Application.Constants.Services;
using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Services;
using TaskManager.Application.Tests.Constants;
using TaskManager.Domain;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Tests.Services;

public sealed class TaskReportCalculatorTests
{
    private readonly TaskReportCalculator _taskReportCalculator = new();

    [Fact]
    public void Calculate_WhenEmpty_ReturnsZeroCountsAndRate()
    {
        TaskReportDto report = _taskReportCalculator.Calculate(UserTaskPeriod.Daily, Array.Empty<UserTask>());

        Assert.Equal(UserTaskPeriod.Daily, report.Period);
        Assert.Equal(0, report.TotalCount);
        Assert.Equal(0, report.CompletedCount);
        Assert.Equal(0, report.PendingCount);
        Assert.Equal(0.0, report.CompletionRate);
    }

    [Fact]
    public void Calculate_RoundsCompletionRateToConfiguredDecimals()
    {
        Guid userId = Guid.NewGuid();
        UserTask[] tasks =
        [
            new UserTask(userId, "task 1", null, UserTaskStatus.Completed, UserTaskPeriod.Weekly, TimeUtils.Now()),
            new UserTask(userId, "task 2", null, UserTaskStatus.Pending, UserTaskPeriod.Weekly, TimeUtils.Now()),
            new UserTask(userId, "task 3", null, UserTaskStatus.Pending, UserTaskPeriod.Weekly, TimeUtils.Now()),
        ];

        TaskReportDto report = _taskReportCalculator.Calculate(UserTaskPeriod.Weekly, tasks);

        double expected = Math.Round(
            (1 / 3.0) * UserTaskServiceConstants.FullPercentage,
            UserTaskServiceConstants.DecimalPlaces);

        Assert.Equal(3, report.TotalCount);
        Assert.Equal(1, report.CompletedCount);
        Assert.Equal(2, report.PendingCount);
        Assert.Equal(expected, report.CompletionRate);
    }
}
