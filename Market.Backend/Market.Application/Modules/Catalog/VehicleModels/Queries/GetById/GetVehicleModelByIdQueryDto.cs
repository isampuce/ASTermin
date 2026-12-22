namespace Market.Application.Modules.Catalog.VehicleModels.Queries.GetById;

public sealed class GetVehicleModelByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int VehicleMakeId { get; init; }
}