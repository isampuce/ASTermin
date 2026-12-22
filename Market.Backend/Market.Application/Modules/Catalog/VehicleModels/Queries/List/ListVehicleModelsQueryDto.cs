namespace Market.Application.Modules.Catalog.VehicleModels.Queries.List;

public sealed class ListVehicleModelsQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int VehicleMakeId { get; init; }
    public required string VehicleMakeName { get; init; }
}