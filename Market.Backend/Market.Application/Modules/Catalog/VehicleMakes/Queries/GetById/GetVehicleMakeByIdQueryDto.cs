namespace Market.Application.Modules.Catalog.VehicleMakes.Queries.GetById;

public sealed class GetVehicleMakeByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}