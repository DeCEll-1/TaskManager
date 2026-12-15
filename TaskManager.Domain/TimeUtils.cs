namespace TaskManager.Domain;

internal class TimeUtils
{
    // seperate method incase the now needs to get refactored
    public static DateTime Now() => DateTime.UtcNow;
}
