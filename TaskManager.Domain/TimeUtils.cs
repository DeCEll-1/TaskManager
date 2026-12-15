namespace TaskManager.Domain;

public class TimeUtils
{
    // seperate method incase the now needs to get refactored
    public static DateTime Now() => DateTime.UtcNow;
}
