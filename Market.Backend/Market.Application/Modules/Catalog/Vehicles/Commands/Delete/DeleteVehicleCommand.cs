namespace Market.Application.Modules.Catalog.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}