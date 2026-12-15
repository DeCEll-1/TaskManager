namespace TaskManager.Domain.Constants.ErrorMessages;

public static class TaskErrorMessages
{
    public const string InvalidUser = "Task owner identifier cannot be empty.";
    public const string InvalidTitle = "Title must be between {0} and {1} characters.";
    public const string InvalidDescription = "Description cannot exceed {0} characters.";
    public const string InvalidStatus = "Task status is outside allowed values.";
    public const string InvalidPeriod = "Task period is outside allowed values.";
    public const string InvalidDate = "Task start date is out of valid range.";
}
