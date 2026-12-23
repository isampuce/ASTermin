namespace Market.Application.Modules.Sales.Reservations.Queries.GetOptions;

public sealed class GetReservationOptionsQueryHandler(IAppDbContext context)
    : IRequestHandler<GetReservationOptionsQuery, GetReservationOptionsQueryDto>
{
    public async Task<GetReservationOptionsQueryDto> Handle(
        GetReservationOptionsQuery request, CancellationToken ct)
    {
        var settings = await context.WorkshopSettings
            .AsNoTracking()
            .SingleAsync(ct);

        // Email and phone are not sent to the client
        var mechanics = await context.Mechanics
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.User!.Lastname)
            .ThenBy(x => x.User!.Firstname)
            .Select(x => new ReservationMechanicDto
            {
                Id = x.Id,
                Name = x.User!.Firstname + " " + x.User.Lastname,
                Specialization = x.Specialization
            })
            .ToListAsync(ct);

        return new GetReservationOptionsQueryDto
        {
            DepositPercent = settings.DepositPercent,
            RefundDeadlineHours = settings.RefundDeadlineHours,
            Mechanics = mechanics
        };
    }
}