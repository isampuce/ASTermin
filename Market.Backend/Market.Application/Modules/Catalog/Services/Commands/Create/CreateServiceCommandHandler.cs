namespace Market.Application.Modules.Catalog.Services.Commands.Create;

public sealed class CreateServiceCommandHandler(IAppDbContext context)
    : IRequestHandler<CreateServiceCommand, int>
{
    public async Task<int> Handle(CreateServiceCommand request, CancellationToken ct)
    {
        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(x => x.Id == request.ServiceCategoryId, ct);

        if (category is null)
            throw new MarketNotFoundException("Kategorija usluga nije pronađena.");

        // New services can only go into an active category
        if (!category.IsEnabled)
            throw new MarketConflictException($"Kategorija {category.Name} nije aktivna.");

        var name = request.Name.Trim();

        // Two services cannot have the same name
        var exists = await context.Services
            .AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Usluga {name} već postoji.");

        var service = new ServiceEntity
        {
            Name = name,
            Description = request.Description?.Trim(),
            DurationMinutes = request.DurationMinutes,
            Price = request.Price,
            ServiceCategoryId = category.Id,
            IsEnabled = request.IsEnabled
        };

        context.Services.Add(service);
        await context.SaveChangesAsync(ct);

        return service.Id;
    }
}