using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Domain;

public static class RangeExtensions
{
    public static bool IsBetween<T>(this T value, T boundA, T boundB, bool inclusive = true)
        where T : IComparable<T>
    {
        var min = boundA.CompareTo(boundB) <= 0 ? boundA : boundB;
        var max = boundA.CompareTo(boundB) > 0 ? boundA : boundB;

        return inclusive
            ? value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0
            : value.CompareTo(min) > 0 && value.CompareTo(max) < 0;
    }
}
