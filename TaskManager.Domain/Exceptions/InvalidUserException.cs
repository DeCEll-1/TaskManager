namespace TaskManager.Domain.Exceptions;

internal class InvalidUserException : DomainException
{
    public InvalidUserException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
