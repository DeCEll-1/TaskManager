namespace TaskManager.Domain.Exceptions;

public class InvalidUserException : DomainException
{
    public InvalidUserException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
