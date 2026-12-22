namespace Market.Application.Modules.Catalog.VehicleMakes.Queries.GetById;

public sealed class GetVehicleMakeByIdQueryHandler(IAppDbContext context)
    : IRequestHandler<GetVehicleMakeByIdQuery, GetVehicleMakeByIdQueryDto>
{
    public async Task<GetVehicleMakeByIdQueryDto> Handle(GetVehicleMakeByIdQuery request, CancellationToken ct)
    {
        var make = await context.VehicleMakes
            .Where(x => x.Id == request.Id)
            .Select(x => new GetVehicleMakeByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name
            })
            .FirstOrDefaultAsync(ct);

        if (make is null)
            throw new MarketNotFoundException("Marka vozila nije pronađena.");

        return make;
    }
}