using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.Constants.ErrorMessages;

public static class ResultErrorMessages
{
    public const string SuccessfulResultContainsError = "Successful result cannot contain an error.";
    public const string FailedResultLacksError = "Failed result must contain an error.";
    public const string TriedAccessingFailedResultValue = "Cannot access Value of a failed result.";
}
