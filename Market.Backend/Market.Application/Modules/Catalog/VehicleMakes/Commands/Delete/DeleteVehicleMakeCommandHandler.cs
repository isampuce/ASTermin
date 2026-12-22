namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Delete;

public sealed class DeleteVehicleMakeCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteVehicleMakeCommand, Unit>
{
    public async Task<Unit> Handle(DeleteVehicleMakeCommand request, CancellationToken ct)
    {
        var make = await context.VehicleMakes
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (make is null)
            throw new MarketNotFoundException("Marka vozila nije pronađena.");

        // A make that still has models cannot be deleted
        var hasModels = await context.VehicleModels
            .AnyAsync(x => x.VehicleMakeId == make.Id, ct);

        if (hasModels)
            throw new MarketConflictException($"Marka {make.Name} ima modele i ne može se obrisati.");

        context.VehicleMakes.Remove(make);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}