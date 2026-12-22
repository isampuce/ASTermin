namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Delete;

public sealed class DeleteServiceCategoryCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteServiceCategoryCommand, Unit>
{
    public async Task<Unit> Handle(DeleteServiceCategoryCommand request, CancellationToken ct)
    {
        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (category is null)
            throw new MarketNotFoundException("Kategorija usluga nije pronađena.");

        context.ServiceCategories.Remove(category);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}