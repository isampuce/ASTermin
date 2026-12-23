namespace Market.Application.Modules.Catalog.Mechanics.Common;

/// <summary>
/// Working hours for one day. Used when saving and when listing mechanics.
/// </summary>
public sealed class MechanicWorkingHourItem
{
    public required DayOfWeek DayOfWeek { get; init; }
    public required TimeOnly StartTime { get; init; }
    public required TimeOnly EndTime { get; init; }
}