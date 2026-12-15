namespace TaskManager.Application.Exceptions.Auth;

public sealed class ConflictException : ApplicationException
{
    public ConflictException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
