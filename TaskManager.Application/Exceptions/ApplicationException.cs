namespace TaskManager.Application.Exceptions;

public abstract class ApplicationException : Exception
{
    public string ErrorCode { get; }

    protected ApplicationException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }
}
