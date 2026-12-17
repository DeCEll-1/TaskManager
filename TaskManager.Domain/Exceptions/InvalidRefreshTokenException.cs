namespace TaskManager.Domain.Exceptions;

public class InvalidRefreshTokenException : DomainException
{
    public InvalidRefreshTokenException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
