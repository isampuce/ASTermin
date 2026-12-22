namespace Market.Application.Modules.Catalog.Vehicles.Queries.List;

public sealed class ListVehiclesQuery : BasePagedQuery<ListVehiclesQueryDto>
{
    public string? Search { get; init; }
}