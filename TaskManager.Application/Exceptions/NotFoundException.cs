using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.Exceptions;

public sealed class NotFoundException : TaskManagerApplicationException
{
    public NotFoundException(string errorCode, string message)
        : base(errorCode, message)
    {
    }
}
