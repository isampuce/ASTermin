namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Delete;

public sealed class DeleteVehicleModelCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}