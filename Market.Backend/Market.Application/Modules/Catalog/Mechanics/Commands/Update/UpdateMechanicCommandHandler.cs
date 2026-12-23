using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Commands.Update;

public sealed class UpdateMechanicCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateMechanicCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMechanicCommand request, CancellationToken ct)
    {
        var mechanic = await context.Mechanics
            .Include(x => x.User)
            .Include(x => x.WorkingHours)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (mechanic is null)
            throw new MarketNotFoundException("Mehaničar nije pronađen.");

        mechanic.User!.Firstname = request.Firstname.Trim();
        mechanic.User.Lastname = request.Lastname.Trim();
        mechanic.Phone = request.Phone.TrimToNull();
        mechanic.Specialization = request.Specialization.TrimToNull();
        mechanic.IsActive = request.IsActive;

        UpdateWorkingHours(mechanic, request.WorkingHours);

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }

    private void UpdateWorkingHours(MechanicEntity mechanic, List<MechanicWorkingHourItem> items)
    {
        // Days that are no longer in the list become days off
        var removed = mechanic.WorkingHours
            .Where(x => items.All(item => item.DayOfWeek != x.DayOfWeek))
            .ToList();

        context.MechanicWorkingHours.RemoveRange(removed);

        foreach (var item in items)
        {
            var existing = mechanic.WorkingHours
                .FirstOrDefault(x => x.DayOfWeek == item.DayOfWeek);

            if (existing is null)
            {
                mechanic.WorkingHours.Add(new MechanicWorkingHourEntity
                {
                    DayOfWeek = item.DayOfWeek,
                    StartTime = item.StartTime,
                    EndTime = item.EndTime
                });
            }
            else
            {
                existing.StartTime = item.StartTime;
                existing.EndTime = item.EndTime;
            }
        }
    }
}