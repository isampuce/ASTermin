namespace Market.Application.Modules.Catalog.ServiceCategories.Queries.List;

public sealed class ListServiceCategoriesQueryHandler(IAppDbContext context)
    : IRequestHandler<ListServiceCategoriesQuery, PageResult<ListServiceCategoriesQueryDto>>
{
    public async Task<PageResult<ListServiceCategoriesQueryDto>> Handle(
        ListServiceCategoriesQuery request, CancellationToken ct)
    {
        var query = context.ServiceCategories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(x => x.Name.Contains(request.Search));

        if (request.OnlyEnabled is not null)
            query = query.Where(x => x.IsEnabled == request.OnlyEnabled);

        var result = query
            .OrderBy(x => x.Name)
            .Select(x => new ListServiceCategoriesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                IsEnabled = x.IsEnabled
            });

        return await PageResult<ListServiceCategoriesQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}