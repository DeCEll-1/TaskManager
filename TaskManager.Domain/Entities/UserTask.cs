using System.Globalization;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Constants.ErrorCodes;
using TaskManager.Domain.Constants.ErrorMessages;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain.Entities;

public class UserTask : BaseEntity
{
    public Guid UserId { get; private set; } = Guid.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public UserTaskStatus Status { get; private set; }
    public UserTaskPeriod Period { get; private set; }
    public DateTime StartDate { get; private set; }

    private UserTask() { }

    public UserTask(
        Guid userId,
        string title,
        string? description,
        UserTaskStatus status,
        UserTaskPeriod period,
        DateTime startDate) : base()
    {
        this.UserId = userId;
        this.Title = title?.Trim() ?? string.Empty;
        this.Description = NormalizeDescription(description);
        this.Status = status;
        this.Period = period;
        this.StartDate = startDate;
        Validate(this);
    }

    public void Update(
        string title,
        string? description,
        UserTaskStatus status,
        UserTaskPeriod period,
        DateTime startDate)
    {
        this.Title = title?.Trim() ?? string.Empty;
        this.Description = NormalizeDescription(description);
        this.Status = status;
        this.Period = period;
        this.StartDate = startDate;
        Validate(this);
        this.Touch();
    }

    public void UpdateStatus(UserTaskStatus status)
    {
        this.Status = status;
        Validate(this);
        this.Touch();
    }

    private static string? NormalizeDescription(string? description)
    {
        var trimmed = description?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    public static void Validate(UserTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        Validate(task as BaseEntity);

        if (task.UserId == Guid.Empty)
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidUser,
                TaskErrorMessages.InvalidUser);

        if (string.IsNullOrWhiteSpace(task.Title) ||
                task.Title.Length < UserTaskConstants.MinTitleLength ||
                task.Title.Length > UserTaskConstants.MaxTitleLength)
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidTitle,
                string.Format(
                    CultureInfo.InvariantCulture,
                    TaskErrorMessages.InvalidTitle,
                    UserTaskConstants.MinTitleLength,
                    UserTaskConstants.MaxTitleLength));

        if (task.Description is not null && task.Description.Length > UserTaskConstants.MaxDescriptionLength)
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidDescription,
                string.Format(
                    CultureInfo.InvariantCulture,
                    TaskErrorMessages.InvalidDescription,
                    UserTaskConstants.MaxDescriptionLength));

        if (!Enum.IsDefined(task.Status))
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidStatus,
                TaskErrorMessages.InvalidStatus);

        if (!Enum.IsDefined(task.Period))
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidPeriod,
                TaskErrorMessages.InvalidPeriod);

        if (task.StartDate == DateTime.MinValue || task.StartDate == DateTime.MaxValue)
            throw new InvalidUserTaskException(
                TaskErrorCodes.InvalidDate,
                TaskErrorMessages.InvalidDate);
    }
}
