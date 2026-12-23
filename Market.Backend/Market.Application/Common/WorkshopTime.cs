namespace Market.Application.Common;

/// <summary>
/// Working hours are in local time, but dates in the database are in UTC.
/// </summary>
public static class WorkshopTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    public static DateTime ToUtc(DateOnly date, TimeOnly time)
    {
        return TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(time), Zone);
    }
}