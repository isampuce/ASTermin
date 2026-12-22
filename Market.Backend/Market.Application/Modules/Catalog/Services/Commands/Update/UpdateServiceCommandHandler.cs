namespace Market.Application.Modules.Catalog.Services.Commands.Update;

public sealed class UpdateServiceCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateServiceCommand, Unit>
{
    public async Task<Unit> Handle(UpdateServiceCommand request, CancellationToken ct)
    {
        var service = await context.Services
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (service is null)
            throw new MarketNotFoundException("Usluga nije pronađena.");

        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(x => x.Id == request.ServiceCategoryId, ct);

        if (category is null)
            throw new MarketNotFoundException("Kategorija usluga nije pronađena.");

        // A service can stay in a disabled category, but it cannot be moved into one
        if (!category.IsEnabled && service.ServiceCategoryId != category.Id)
            throw new MarketConflictException($"Kategorija {category.Name} nije aktivna.");

        var name = request.Name.Trim();

        // Skip the service being edited, otherwise it would conflict with itself
        var exists = await context.Services
            .AnyAsync(x => x.Id != request.Id && x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Usluga {name} već postoji.");

        service.Name = name;
        service.Description = request.Description?.Trim();
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        service.ServiceCategoryId = category.Id;
        service.IsEnabled = request.IsEnabled;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}