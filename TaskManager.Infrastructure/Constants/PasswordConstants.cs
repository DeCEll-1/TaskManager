using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Infrastructure.Constants;

public static class PasswordConstants
{
    public const int MaxVerificationIterations = 1_000_000;
    public const int MinVerificationIterations = 1_000;
    public const int MinSaltByteLength = 8;
}
