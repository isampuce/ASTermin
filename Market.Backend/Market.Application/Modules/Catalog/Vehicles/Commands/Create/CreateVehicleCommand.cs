namespace Market.Application.Modules.Catalog.Vehicles.Commands.Create;

public sealed class CreateVehicleCommand : IRequest<int>
{
    public int VehicleModelId { get; set; }
    public int Year { get; set; }
    public required string LicensePlate { get; set; }
}