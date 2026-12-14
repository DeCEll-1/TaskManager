namespace TaskManager.Domain.Exceptions;

public class InvalidUserTaskException : DomainException
{
    public InvalidUserTaskException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
