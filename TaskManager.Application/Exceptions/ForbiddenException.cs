using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.Exceptions;

public sealed class ForbiddenException : TaskManagerApplicationException
{
    public ForbiddenException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
