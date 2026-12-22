namespace Market.Application.Modules.Catalog.VehicleMakes.Queries.List;

public sealed class ListVehicleMakesQueryHandler(IAppDbContext context)
    : IRequestHandler<ListVehicleMakesQuery, PageResult<ListVehicleMakesQueryDto>>
{
    public async Task<PageResult<ListVehicleMakesQueryDto>> Handle(
        ListVehicleMakesQuery request, CancellationToken ct)
    {
        var query = context.VehicleMakes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(x => x.Name.Contains(request.Search));

        var result = query
            .OrderBy(x => x.Name)
            .Select(x => new ListVehicleMakesQueryDto
            {
                Id = x.Id,
                Name = x.Name
            });

        return await PageResult<ListVehicleMakesQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}