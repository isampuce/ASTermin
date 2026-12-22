namespace Market.Application.Modules.Catalog.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateVehicleCommand, Unit>
{
    public async Task<Unit> Handle(UpdateVehicleCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Someone else's vehicle is treated as if it does not exist
        var vehicle = await context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId, ct);

        if (vehicle is null)
            throw new MarketNotFoundException("Vozilo nije pronađeno.");

        var modelExists = await context.VehicleModels
            .AnyAsync(x => x.Id == request.VehicleModelId, ct);

        if (!modelExists)
            throw new MarketNotFoundException("Model vozila nije pronađen.");

        var licensePlate = request.LicensePlate.Trim().ToUpperInvariant();

        var exists = await context.Vehicles
            .AnyAsync(x => x.Id != request.Id && x.UserId == userId && x.LicensePlate == licensePlate, ct);

        if (exists)
            throw new MarketConflictException($"Vozilo {licensePlate} već postoji.");

        vehicle.VehicleModelId = request.VehicleModelId;
        vehicle.Year = request.Year;
        vehicle.LicensePlate = licensePlate;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}