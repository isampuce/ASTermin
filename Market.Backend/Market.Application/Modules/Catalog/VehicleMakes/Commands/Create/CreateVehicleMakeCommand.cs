namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Create;

public sealed class CreateVehicleMakeCommand : IRequest<int>
{
    public required string Name { get; set; }
}