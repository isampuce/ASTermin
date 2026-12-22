namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Delete;

public sealed class DeleteVehicleModelCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteVehicleModelCommand, Unit>
{
    public async Task<Unit> Handle(DeleteVehicleModelCommand request, CancellationToken ct)
    {
        var model = await context.VehicleModels
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (model is null)
            throw new MarketNotFoundException("Model vozila nije pronađen.");
      
        var hasVehicles = await context.Vehicles
            .AnyAsync(x => x.VehicleModelId == model.Id, ct);

        if (hasVehicles)
            throw new MarketConflictException($"Model {model.Name} ima vozila i ne može se obrisati.");

        context.VehicleModels.Remove(model);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}