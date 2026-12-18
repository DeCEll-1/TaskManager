using TaskManager.Application.Constants.ErrorMessages;

namespace TaskManager.Application.Results;

// this exists while we have ResultT as not everything returns a value in the result
public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException(ResultErrorMessages.SuccessfulResultContainsError);

        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException(ResultErrorMessages.FailedResultLacksError);

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
}
