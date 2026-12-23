using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents the working hours of a mechanic for one day of the week.
/// A day without a record is a day off.
/// </summary>
public class MechanicWorkingHourEntity : BaseEntity
{
    public int MechanicId { get; set; }
    public MechanicEntity? Mechanic { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    // Local time in the workshop
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}