namespace TaskManager.Application.Exceptions.Auth;

public sealed class ConflictException : TaskManagerApplicationException
{
    public ConflictException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
