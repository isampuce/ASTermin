namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Update;

public sealed class UpdateVehicleModelCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int VehicleMakeId { get; set; }
}