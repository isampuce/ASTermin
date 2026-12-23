using System.Globalization;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

public sealed class CreateReservationCommandHandler(
    IAppDbContext context,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<CreateReservationCommand, int>
{
    public async Task<int> Handle(CreateReservationCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Clients can book only for their own vehicles
        var ownsVehicle = await context.Vehicles
            .AnyAsync(x => x.Id == request.VehicleId && x.UserId == userId, ct);

        if (!ownsVehicle)
            throw new MarketNotFoundException("Vozilo nije pronađeno.");

        var services = await context.Services
            .AsNoTracking()
            .Where(x => request.ServiceIds.Contains(x.Id) && x.IsEnabled && x.ServiceCategory!.IsEnabled)
            .ToListAsync(ct);

        if (services.Count != request.ServiceIds.Count)
            throw new MarketConflictException("Neka od izabranih usluga više nije dostupna.");

        var mechanic = await context.Mechanics
            .Include(x => x.WorkingHours)
            .FirstOrDefaultAsync(x => x.Id == request.MechanicId && x.IsActive, ct);

        if (mechanic is null)
            throw new MarketNotFoundException("Mehaničar nije pronađen.");

        var duration = TimeSpan.FromMinutes(services.Sum(x => x.DurationMinutes));

        if (!IsWithinWorkingHours(mechanic, request.Date, request.StartTime, duration))
            throw new MarketConflictException("Mehaničar ne radi u izabranom terminu.");

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var startsAtUtc = WorkshopTime.ToUtc(request.Date, request.StartTime);
        var endsAtUtc = startsAtUtc + duration;

        if (startsAtUtc <= nowUtc)
            throw new MarketConflictException("Termin mora biti u budućnosti.");

        // Two appointments overlap if each one starts before the other one ends
        var isTaken = await context.Reservations
            .AnyAsync(x => x.MechanicId == mechanic.Id
                && x.Status != ReservationStatusType.Rejected
                && x.Status != ReservationStatusType.Cancelled
                && x.StartsAtUtc < endsAtUtc
                && x.EndsAtUtc > startsAtUtc, ct);

        if (isTaken)
            throw new MarketConflictException("Izabrani termin je zauzet.");

        var depositPercent = await context.WorkshopSettings
            .Select(x => x.DepositPercent)
            .SingleAsync(ct);

        var totalAmount = services.Sum(x => x.Price);

        var reservation = new ReservationEntity
        {
            ReferenceNumber = GenerateReferenceNumber(nowUtc),
            UserId = userId,
            VehicleId = request.VehicleId,
            MechanicId = mechanic.Id,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = endsAtUtc,
            Status = ReservationStatusType.AwaitingPayment,
            ProblemDescription = request.ProblemDescription.TrimToNull(),
            TotalAmount = totalAmount,
            DepositAmount = Math.Round(totalAmount * depositPercent / 100, 2, MidpointRounding.AwayFromZero),
            Items = services
                .Select(x => new ReservationItemEntity
                {
                    ServiceId = x.Id,
                    ServiceName = x.Name,
                    Price = x.Price,
                    DurationMinutes = x.DurationMinutes
                })
                .ToList()
        };

        context.Reservations.Add(reservation);
        mechanic.BookingVersion++;

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Someone else booked this mechanic after we checked if the time is free
            throw new MarketConflictException("Neko je upravo rezervisao kod ovog mehaničara. Pokušajte ponovo.");
        }

        return reservation.Id;
    }

    private static bool IsWithinWorkingHours(
        MechanicEntity mechanic, DateOnly date, TimeOnly startTime, TimeSpan duration)
    {
        var hours = mechanic.WorkingHours.FirstOrDefault(x => x.DayOfWeek == date.DayOfWeek);

        return hours is not null
            && startTime >= hours.StartTime
            && startTime.ToTimeSpan() + duration <= hours.EndTime.ToTimeSpan();
    }

    /// <summary>
    /// For example REZ-20261224-1A2B3C4D (date + 8 random characters).
    /// </summary>
    private static string GenerateReferenceNumber(DateTime nowUtc)
    {
        var random = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return string.Create(CultureInfo.InvariantCulture, $"REZ-{nowUtc:yyyyMMdd}-{random}");
    }
}