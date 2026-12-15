using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskReportCalculator
{
    TaskReportDto Calculate(UserTaskPeriod period, IEnumerable<UserTask> tasks);
}
