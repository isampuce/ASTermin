namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Update;

public sealed class UpdateServiceCategoryCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateServiceCategoryCommand, Unit>
{
    public async Task<Unit> Handle(UpdateServiceCategoryCommand request, CancellationToken ct)
    {
        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (category is null)
            throw new MarketNotFoundException("Kategorija usluga nije pronađena.");

        var name = request.Name.Trim();

        // Skip the category being edited, otherwise it would conflict with itself
        var exists = await context.ServiceCategories
            .AnyAsync(x => x.Id != request.Id && x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Kategorija usluga {name} već postoji.");

        category.Name = name;
        category.IsEnabled = request.IsEnabled;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}