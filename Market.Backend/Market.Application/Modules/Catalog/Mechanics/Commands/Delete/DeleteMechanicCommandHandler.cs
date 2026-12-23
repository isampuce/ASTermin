namespace Market.Application.Modules.Catalog.Mechanics.Commands.Delete;

public sealed class DeleteMechanicCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteMechanicCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMechanicCommand request, CancellationToken ct)
    {
        var mechanic = await context.Mechanics
            .Include(x => x.User)
            .Include(x => x.WorkingHours)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (mechanic is null)
            throw new MarketNotFoundException("Mehaničar nije pronađen.");

        // A mechanic with reservations can only be deactivated
        if (await context.Reservations.AnyAsync(x => x.MechanicId == mechanic.Id, ct))
            throw new MarketConflictException("Mehaničar ima rezervacije. Umjesto brisanja ga označite kao neaktivnog.");

        // The account is deleted too, so a former mechanic can no longer sign in
        context.MechanicWorkingHours.RemoveRange(mechanic.WorkingHours);
        context.Mechanics.Remove(mechanic);
        context.Users.Remove(mechanic.User!);

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}