namespace TaskManager.Application.Results;

public enum ErrorType
{
    None = 1,
    Validation = 2,
    Unauthorized = 3,
    Forbidden = 4,
    NotFound = 5,
    Conflict = 6
}
