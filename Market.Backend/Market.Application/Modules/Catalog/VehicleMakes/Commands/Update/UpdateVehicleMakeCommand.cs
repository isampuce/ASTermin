namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Update;

public sealed class UpdateVehicleMakeCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
}