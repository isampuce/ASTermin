namespace Market.Application.Modules.Catalog.Vehicles.Commands.Create;

public sealed class CreateVehicleCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<CreateVehicleCommand, int>
{
    public async Task<int> Handle(CreateVehicleCommand request, CancellationToken ct)
    {
        // The owner is always the signed-in user, it is never sent by the client
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var modelExists = await context.VehicleModels
            .AnyAsync(x => x.Id == request.VehicleModelId, ct);

        if (!modelExists)
            throw new MarketNotFoundException("Model vozila nije pronađen.");

        var licensePlate = request.LicensePlate.Trim().ToUpperInvariant();

        var exists = await context.Vehicles
            .AnyAsync(x => x.UserId == userId && x.LicensePlate == licensePlate, ct);

        if (exists)
            throw new MarketConflictException($"Vozilo {licensePlate} već postoji.");

        var vehicle = new VehicleEntity
        {
            UserId = userId,
            VehicleModelId = request.VehicleModelId,
            Year = request.Year,
            LicensePlate = licensePlate
        };

        context.Vehicles.Add(vehicle);
        await context.SaveChangesAsync(ct);

        return vehicle.Id;
    }
}