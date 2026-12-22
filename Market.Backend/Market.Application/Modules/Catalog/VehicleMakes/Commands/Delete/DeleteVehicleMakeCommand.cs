namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Delete;

public sealed class DeleteVehicleMakeCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}