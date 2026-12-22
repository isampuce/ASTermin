namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Create;

public sealed class CreateVehicleModelCommandHandler(IAppDbContext context)
    : IRequestHandler<CreateVehicleModelCommand, int>
{
    public async Task<int> Handle(CreateVehicleModelCommand request, CancellationToken ct)
    {
        var makeExists = await context.VehicleMakes
            .AnyAsync(x => x.Id == request.VehicleMakeId, ct);

        if (!makeExists)
            throw new MarketNotFoundException("Marka vozila nije pronađena.");

        var name = request.Name.Trim();

        // One make cannot have two models with the same name
        var exists = await context.VehicleModels
            .AnyAsync(x => x.VehicleMakeId == request.VehicleMakeId && x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Model {name} već postoji za ovu marku.");

        var model = new VehicleModelEntity
        {
            Name = name,
            VehicleMakeId = request.VehicleMakeId
        };

        context.VehicleModels.Add(model);
        await context.SaveChangesAsync(ct);

        return model.Id;
    }
}