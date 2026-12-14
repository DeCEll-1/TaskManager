using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain;

public class UserTask : BaseEntity
{
    public Guid UserId { get; private set; } = Guid.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskStatus Status { get; private set; }
    public TaskPeriod Period { get; private set; }
    public DateTime StartDate { get; private set; }
    private UserTask() { }

    public UserTask(Guid userId, string title, string? description, TaskStatus status, TaskPeriod period, DateTime startDate) : base()
    {
        this.UserId = userId;
        this.Title = title?.Trim() ?? string.Empty;
        this.Description = description;
        this.Status = status;
        this.Period = period;
        this.StartDate = startDate;
        Validate(this);
    }

    public static void Validate(UserTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        Validate(task as BaseEntity);
        if (task.UserId == Guid.Empty)
            throw new InvalidUserTaskException(
                DomainErrorCodes.InvalidTaskUser,
                "Task owner identifier cannot be empty.");

        if (string.IsNullOrWhiteSpace(task.Title))
            throw new InvalidUserTaskException(
                DomainErrorCodes.InvalidTaskTitle,
                "Task title is required.");

        if (!Enum.IsDefined(task.Status))
            throw new InvalidUserTaskException(
                DomainErrorCodes.InvalidTaskStatus,
                "Task status is outside allowed values.");

        if (!Enum.IsDefined(task.Period))
            throw new InvalidUserTaskException(
                DomainErrorCodes.InvalidTaskPeriod,
                "Task period is outside allowed values.");

        if (task.StartDate == DateTime.MinValue || task.StartDate == DateTime.MaxValue)
            throw new InvalidUserTaskException(
                DomainErrorCodes.InvalidTaskDate,
                "Task start date is out of valid range.");
    }
}
