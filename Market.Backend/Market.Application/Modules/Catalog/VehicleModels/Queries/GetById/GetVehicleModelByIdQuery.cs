namespace Market.Application.Modules.Catalog.VehicleModels.Queries.GetById;

public sealed class GetVehicleModelByIdQuery : IRequest<GetVehicleModelByIdQueryDto>
{
    public required int Id { get; set; }
}