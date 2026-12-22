namespace Market.Application.Modules.Catalog.Vehicles.Queries.List;

public sealed class ListVehiclesQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<ListVehiclesQuery, PageResult<ListVehiclesQueryDto>>
{
    public async Task<PageResult<ListVehiclesQueryDto>> Handle(
        ListVehiclesQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Users can see only their own vehicles
        var query = context.Vehicles
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x => x.LicensePlate.Contains(search)
                || x.VehicleModel!.Name.Contains(search)
                || x.VehicleModel!.VehicleMake!.Name.Contains(search));
        }

        var result = query
            .OrderBy(x => x.LicensePlate)
            .Select(x => new ListVehiclesQueryDto
            {
                Id = x.Id,
                VehicleMakeId = x.VehicleModel!.VehicleMakeId,
                VehicleMakeName = x.VehicleModel!.VehicleMake!.Name,
                VehicleModelId = x.VehicleModelId,
                VehicleModelName = x.VehicleModel!.Name,
                Year = x.Year,
                LicensePlate = x.LicensePlate
            });

        return await PageResult<ListVehiclesQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}