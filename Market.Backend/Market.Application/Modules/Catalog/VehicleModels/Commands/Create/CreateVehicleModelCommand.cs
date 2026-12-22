namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Create;

public sealed class CreateVehicleModelCommand : IRequest<int>
{
    public required string Name { get; set; }
    public int VehicleMakeId { get; set; }
}