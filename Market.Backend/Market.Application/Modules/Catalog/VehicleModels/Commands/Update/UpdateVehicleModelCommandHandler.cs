namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Update;

public sealed class UpdateVehicleModelCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateVehicleModelCommand, Unit>
{
    public async Task<Unit> Handle(UpdateVehicleModelCommand request, CancellationToken ct)
    {
        var model = await context.VehicleModels
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (model is null)
            throw new MarketNotFoundException("Model vozila nije pronađen.");

        var makeExists = await context.VehicleMakes
            .AnyAsync(x => x.Id == request.VehicleMakeId, ct);

        if (!makeExists)
            throw new MarketNotFoundException("Marka vozila nije pronađena.");

        var name = request.Name.Trim();

        // Skip the model being edited, otherwise it would conflict with itself
        var exists = await context.VehicleModels
            .AnyAsync(x => x.Id != request.Id
                && x.VehicleMakeId == request.VehicleMakeId
                && x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Model {name} već postoji za ovu marku.");

        model.Name = name;
        model.VehicleMakeId = request.VehicleMakeId;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}