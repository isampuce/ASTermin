namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Update;

public sealed class UpdateVehicleMakeCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateVehicleMakeCommand, Unit>
{
    public async Task<Unit> Handle(UpdateVehicleMakeCommand request, CancellationToken ct)
    {
        var make = await context.VehicleMakes
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (make is null)
            throw new MarketNotFoundException("Marka vozila nije pronađena.");

        var name = request.Name.Trim();

        // Skip the make being edited, otherwise it would conflict with itself
        var exists = await context.VehicleMakes
            .AnyAsync(x => x.Id != request.Id && x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Marka {name} već postoji.");

        make.Name = name;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}