namespace Market.Application.Modules.Catalog.Services.Queries.List;

public sealed class ListServicesQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<ListServicesQuery, PageResult<ListServicesQueryDto>>
{
    public async Task<PageResult<ListServicesQueryDto>> Handle(
        ListServicesQuery request, CancellationToken ct)
    {
        var query = context.Services.AsNoTracking();

        // Only the administrator can see disabled services
        if (!currentUser.IsAdmin)
            query = query.Where(x => x.IsEnabled && x.ServiceCategory!.IsEnabled);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x => x.Name.Contains(search));
        }

        if (request.ServiceCategoryId is not null)
            query = query.Where(x => x.ServiceCategoryId == request.ServiceCategoryId);

        var result = query
            .OrderBy(x => x.Name)
            .Select(x => new ListServicesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DurationMinutes = x.DurationMinutes,
                Price = x.Price,
                ServiceCategoryId = x.ServiceCategoryId,
                ServiceCategoryName = x.ServiceCategory!.Name,
                IsEnabled = x.IsEnabled
            });

        return await PageResult<ListServicesQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}