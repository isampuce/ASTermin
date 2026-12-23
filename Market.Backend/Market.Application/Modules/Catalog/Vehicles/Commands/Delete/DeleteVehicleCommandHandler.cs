namespace Market.Application.Modules.Catalog.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteVehicleCommand, Unit>
{
    public async Task<Unit> Handle(DeleteVehicleCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Someone else's vehicle is treated as if it does not exist
        var vehicle = await context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId, ct);

        if (vehicle is null)
            throw new MarketNotFoundException("Vozilo nije pronađeno.");

        // The vehicle is needed in the reservation history
        if (await context.Reservations.AnyAsync(x => x.VehicleId == vehicle.Id, ct))
            throw new MarketConflictException("Vozilo ima rezervacije i ne može se obrisati.");

        context.Vehicles.Remove(vehicle);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}