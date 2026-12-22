namespace Market.Application.Modules.Catalog.Services.Queries.GetById;

public sealed class GetServiceByIdQueryHandler(IAppDbContext context)
    : IRequestHandler<GetServiceByIdQuery, GetServiceByIdQueryDto>
{
    public async Task<GetServiceByIdQueryDto> Handle(GetServiceByIdQuery request, CancellationToken ct)
    {
        var service = await context.Services
            .Where(x => x.Id == request.Id)
            .Select(x => new GetServiceByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DurationMinutes = x.DurationMinutes,
                Price = x.Price,
                ServiceCategoryId = x.ServiceCategoryId,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (service is null)
            throw new MarketNotFoundException("Usluga nije pronađena.");

        return service;
    }
}