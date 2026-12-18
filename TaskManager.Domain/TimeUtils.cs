namespace TaskManager.Domain;

public class TimeUtils
{
    // seperate method incase the now needs to get refactored
    public static DateTime Now() => DateTime.UtcNow;

    /// <summary>
    /// converts inputted time into normalised time for the domain
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static DateTime Normalize(DateTime dateTime) =>
        Now().Kind == DateTimeKind.Local
            ? dateTime.ToLocalTime()
            : dateTime.ToUniversalTime();
}
