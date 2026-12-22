namespace Market.Application.Modules.Catalog.VehicleMakes.Queries.GetById;

public sealed class GetVehicleMakeByIdQuery : IRequest<GetVehicleMakeByIdQueryDto>
{
    public required int Id { get; set; }
}