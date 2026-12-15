using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public sealed class TaskReportCalculator : ITaskReportCalculator
{
    private const double _fullPercentage = 100.0;
    private const int _fecimalPlaces = 2;

    public TaskReportDto Calculate(UserTaskPeriod period, IEnumerable<UserTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        int totalCount = 0;
        int completedCount = 0;
        int pendingCount = 0;

        foreach (var task in tasks)
        {
            totalCount++;

            if (task.Status == UserTaskStatus.Completed)
                completedCount++;
            else if (task.Status == UserTaskStatus.Pending)
                pendingCount++;
        }

        double completionRate = totalCount == 0
            ? 0.0
            : Math.Round((completedCount / (double)totalCount) * _fullPercentage, _fecimalPlaces);

        return new TaskReportDto(
            period,
            totalCount,
            completedCount,
            pendingCount,
            completionRate);
    }
}
