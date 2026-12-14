namespace TaskManager.Domain.Exceptions;

public static class DomainErrorCodes
{
    #region TASK
    public const string InvalidTaskUser = "TASK_INVALID_USER";
    public const string InvalidTaskTitle = "TASK_INVALID_TITLE";
    public const string InvalidTaskStatus = "TASK_INVALID_STATUS";
    public const string InvalidTaskPeriod = "TASK_INVALID_PERIOD";
    public const string InvalidTaskDate = "TASK_INVALID_DATE";
    #endregion
    #region ENTITY
    public const string InvalidCreatedAt = "ENTITY_INVALID_CREATED";
    public const string InvalidUpdatedAt = "ENTITY_INVALID_UPDATED";
    public const string InvalidDeletedAt = "ENTITY_INVALID_DELETED";
    #endregion
}
