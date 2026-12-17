namespace TaskManager.Domain;

public class TimeUtils
{
    // seperate method incase the now needs to get refactored
    public static DateTime Now() => DateTime.UtcNow;

    public static DateTime Normalize(DateTime dateTime) =>
        Now().Kind == DateTimeKind.Local
            ? dateTime.ToLocalTime()
            : dateTime.ToUniversalTime();
}
