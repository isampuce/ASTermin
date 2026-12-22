namespace Market.Application.Modules.Catalog.VehicleMakes.Queries.List;

public sealed class ListVehicleMakesQuery : BasePagedQuery<ListVehicleMakesQueryDto>
{
    public string? Search { get; init; }
}