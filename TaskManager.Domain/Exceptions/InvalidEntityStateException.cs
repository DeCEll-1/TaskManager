namespace TaskManager.Domain.Exceptions;

internal class InvalidEntityStateException : DomainException
{
    public InvalidEntityStateException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
