namespace TaskManager.Domain.Exceptions;

public class InvalidEntityStateException : DomainException
{
    public InvalidEntityStateException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
