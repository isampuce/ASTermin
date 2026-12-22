namespace Market.Application.Modules.Catalog.Vehicles.Queries.List;

public sealed class ListVehiclesQueryDto
{
    public required int Id { get; init; }
    public required int VehicleMakeId { get; init; }
    public required string VehicleMakeName { get; init; }
    public required int VehicleModelId { get; init; }
    public required string VehicleModelName { get; init; }
    public required int Year { get; init; }
    public required string LicensePlate { get; init; }
}