namespace TaskManager.Application.Exceptions;

public abstract class TaskManagerApplicationException : Exception
{
    public string ErrorCode { get; }

    protected TaskManagerApplicationException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }
}
