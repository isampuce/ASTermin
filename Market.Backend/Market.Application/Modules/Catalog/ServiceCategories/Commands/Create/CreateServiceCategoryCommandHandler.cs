namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Create;

public sealed class CreateServiceCategoryCommandHandler(IAppDbContext context)
    : IRequestHandler<CreateServiceCategoryCommand, int>
{
    public async Task<int> Handle(CreateServiceCategoryCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();

        // Two categories cannot have the same name
        var exists = await context.ServiceCategories
            .AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Kategorija usluga {name} već postoji.");

        var category = new ServiceCategoryEntity
        {
            Name = name,
            IsEnabled = request.IsEnabled
        };

        context.ServiceCategories.Add(category);
        await context.SaveChangesAsync(ct);

        return category.Id;
    }
}