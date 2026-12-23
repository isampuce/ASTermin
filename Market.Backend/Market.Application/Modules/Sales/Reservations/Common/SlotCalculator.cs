namespace Market.Application.Modules.Sales.Reservations.Common;

/// <summary>
/// Time that is already taken by a reservation.
/// </summary>
public sealed record BusyPeriod(DateTime StartsAtUtc, DateTime EndsAtUtc);

/// <summary>
/// Finds free appointments for one mechanic and one day.
/// It does not use the database, so it is easy to test.
/// </summary>
public static class SlotCalculator
{
    private static readonly TimeSpan Step = TimeSpan.FromMinutes(30);

    public static List<TimeOnly> GetFreeSlots(
        DateOnly date,
        TimeOnly workStart,
        TimeOnly workEnd,
        TimeSpan duration,
        IReadOnlyCollection<BusyPeriod> busyPeriods,
        DateTime nowUtc)
    {
        var slots = new List<TimeOnly>();

        // The first slot is on the full hour or half past
        var start = Step * Math.Ceiling(workStart.ToTimeSpan() / Step);

        // The last slot must end before the mechanic stops working
        for (; start + duration <= workEnd.ToTimeSpan(); start += Step)
        {
            var time = TimeOnly.FromTimeSpan(start);
            var startsAtUtc = WorkshopTime.ToUtc(date, time);
            var endsAtUtc = startsAtUtc + duration;

            var isTaken = busyPeriods
                .Any(x => x.StartsAtUtc < endsAtUtc && x.EndsAtUtc > startsAtUtc);

            if (startsAtUtc > nowUtc && !isTaken)
                slots.Add(time);
        }

        return slots;
    }
}