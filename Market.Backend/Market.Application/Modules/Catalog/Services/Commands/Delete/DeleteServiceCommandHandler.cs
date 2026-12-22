namespace Market.Application.Modules.Catalog.Services.Commands.Delete;

public sealed class DeleteServiceCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteServiceCommand, Unit>
{
    public async Task<Unit> Handle(DeleteServiceCommand request, CancellationToken ct)
    {
        var service = await context.Services
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (service is null)
            throw new MarketNotFoundException("Usluga nije pronađena.");

        context.Services.Remove(service);
        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}