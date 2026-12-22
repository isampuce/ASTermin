namespace Market.Application.Modules.Catalog.VehicleModels.Queries.List;

public sealed class ListVehicleModelsQuery : BasePagedQuery<ListVehicleModelsQueryDto>
{
    public string? Search { get; init; }
    public int? VehicleMakeId { get; init; }
}