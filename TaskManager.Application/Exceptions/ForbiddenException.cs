namespace TaskManager.Application.Exceptions;

public sealed class ForbiddenException : TaskManagerApplicationException
{
    public ForbiddenException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
