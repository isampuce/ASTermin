namespace Market.Application.Modules.Catalog.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required int VehicleModelId { get; set; }
    public required int Year { get; set; }
    public required string LicensePlate { get; set; }
}