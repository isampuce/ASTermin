namespace Market.Application.Modules.Catalog.ServiceCategories.Queries.GetById;

public sealed class GetServiceCategoryByIdQueryHandler(IAppDbContext context)
    : IRequestHandler<GetServiceCategoryByIdQuery, GetServiceCategoryByIdQueryDto>
{
    public async Task<GetServiceCategoryByIdQueryDto> Handle(GetServiceCategoryByIdQuery request, CancellationToken ct)
    {
        var category = await context.ServiceCategories
            .Where(x => x.Id == request.Id)
            .Select(x => new GetServiceCategoryByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (category is null)
            throw new MarketNotFoundException("Kategorija usluga nije pronađena.");

        return category;
    }
}