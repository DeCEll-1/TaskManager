namespace TaskManager.Application.Exceptions.Auth;

public sealed class UnauthorizedException : ApplicationException
{
    public UnauthorizedException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
