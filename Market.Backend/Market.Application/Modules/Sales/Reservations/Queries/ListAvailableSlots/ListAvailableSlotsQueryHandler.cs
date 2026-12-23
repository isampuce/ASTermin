using Market.Application.Modules.Sales.Reservations.Common;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.ListAvailableSlots;

public sealed class ListAvailableSlotsQueryHandler(IAppDbContext context, TimeProvider timeProvider)
    : IRequestHandler<ListAvailableSlotsQuery, List<AvailableDayDto>>
{
    private const int DayCount = 7;

    public async Task<List<AvailableDayDto>> Handle(ListAvailableSlotsQuery request, CancellationToken ct)
    {
        var workingHours = await context.MechanicWorkingHours
            .AsNoTracking()
            .Where(x => x.MechanicId == request.MechanicId && x.Mechanic!.IsActive)
            .ToListAsync(ct);

        var totalMinutes = await context.Services
            .Where(x => request.ServiceIds.Contains(x.Id))
            .SumAsync(x => x.DurationMinutes, ct);

        var fromUtc = WorkshopTime.ToUtc(request.FromDate, TimeOnly.MinValue);
        var toUtc = WorkshopTime.ToUtc(request.FromDate.AddDays(DayCount), TimeOnly.MinValue);

        // One query for the whole week, not one for every day
        var busyPeriods = await context.Reservations
            .AsNoTracking()
            .Where(x => x.MechanicId == request.MechanicId
                && x.Status != ReservationStatusType.Rejected
                && x.Status != ReservationStatusType.Cancelled
                && x.StartsAtUtc < toUtc
                && x.EndsAtUtc > fromUtc)
            .Select(x => new BusyPeriod(x.StartsAtUtc, x.EndsAtUtc))
            .ToListAsync(ct);

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var duration = TimeSpan.FromMinutes(totalMinutes);
        var days = new List<AvailableDayDto>();

        for (var i = 0; i < DayCount; i++)
        {
            var date = request.FromDate.AddDays(i);
            var hours = workingHours.FirstOrDefault(x => x.DayOfWeek == date.DayOfWeek);

            days.Add(new AvailableDayDto
            {
                Date = date,
                // A day without working hours is a day off
                Slots = hours is null
                    ? []
                    : SlotCalculator.GetFreeSlots(
                        date, hours.StartTime, hours.EndTime, duration, busyPeriods, nowUtc)
            });
        }

        return days;
    }
}