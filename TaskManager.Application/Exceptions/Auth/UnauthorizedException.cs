namespace TaskManager.Application.Exceptions.Auth;

public sealed class UnauthorizedException : TaskManagerApplicationException
{
    public UnauthorizedException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
