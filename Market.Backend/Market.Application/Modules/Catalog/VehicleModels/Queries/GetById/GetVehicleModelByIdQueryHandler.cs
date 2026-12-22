namespace Market.Application.Modules.Catalog.VehicleModels.Queries.GetById;

public sealed class GetVehicleModelByIdQueryHandler(IAppDbContext context)
    : IRequestHandler<GetVehicleModelByIdQuery, GetVehicleModelByIdQueryDto>
{
    public async Task<GetVehicleModelByIdQueryDto> Handle(GetVehicleModelByIdQuery request, CancellationToken ct)
    {
        var model = await context.VehicleModels
            .Where(x => x.Id == request.Id)
            .Select(x => new GetVehicleModelByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                VehicleMakeId = x.VehicleMakeId
            })
            .FirstOrDefaultAsync(ct);

        if (model is null)
            throw new MarketNotFoundException("Model vozila nije pronađen.");

        return model;
    }
}