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

        context.VehicleModels.Remove(model);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}