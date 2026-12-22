namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Create;

public sealed class CreateVehicleMakeCommandHandler(IAppDbContext context)
    : IRequestHandler<CreateVehicleMakeCommand, int>
{
    public async Task<int> Handle(CreateVehicleMakeCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();

        // Two makes cannot have the same name
        var exists = await context.VehicleMakes
            .AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Marka {name} već postoji.");

        var make = new VehicleMakeEntity
        {
            Name = name
        };

        context.VehicleMakes.Add(make);
        await context.SaveChangesAsync(ct);

        return make.Id;
    }
}