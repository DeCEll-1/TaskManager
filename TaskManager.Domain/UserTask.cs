namespace TaskManager.Domain;

internal class UserTask : BaseEntity
{
    public string UserId { get; protected set; } = string.Empty;
    public string Title { get; protected set; } = string.Empty;
    public string? Description { get; protected set; }
    public TaskStatus Status { get; protected set; }
    public TaskPeriod Period { get; protected set; }
    public DateTime StartDate { get; protected set; }
}
