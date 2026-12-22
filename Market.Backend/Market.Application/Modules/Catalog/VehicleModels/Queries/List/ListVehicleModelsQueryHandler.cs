namespace Market.Application.Modules.Catalog.VehicleModels.Queries.List;

public sealed class ListVehicleModelsQueryHandler(IAppDbContext context)
    : IRequestHandler<ListVehicleModelsQuery, PageResult<ListVehicleModelsQueryDto>>
{
    public async Task<PageResult<ListVehicleModelsQueryDto>> Handle(
        ListVehicleModelsQuery request, CancellationToken ct)
    {
        var query = context.VehicleModels.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x => x.Name.Contains(search));
        }

        if (request.VehicleMakeId is not null)
            query = query.Where(x => x.VehicleMakeId == request.VehicleMakeId);

        var result = query
            .OrderBy(x => x.VehicleMake!.Name)
            .ThenBy(x => x.Name)
            .Select(x => new ListVehicleModelsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                VehicleMakeId = x.VehicleMakeId,
                VehicleMakeName = x.VehicleMake!.Name
            });

        return await PageResult<ListVehicleModelsQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}