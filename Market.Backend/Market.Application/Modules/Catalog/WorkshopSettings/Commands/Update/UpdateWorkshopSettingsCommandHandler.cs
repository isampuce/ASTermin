namespace Market.Application.Modules.Catalog.WorkshopSettings.Commands.Update;

public sealed class UpdateWorkshopSettingsCommandHandler(IAppDbContext context)
    : IRequestHandler<UpdateWorkshopSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateWorkshopSettingsCommand request, CancellationToken ct)
    {
        var settings = await context.WorkshopSettings.SingleAsync(ct);

        settings.DepositPercent = request.DepositPercent;
        settings.RefundDeadlineHours = request.RefundDeadlineHours;
        settings.ReminderTime = request.ReminderTime;
        settings.UnpaidExpiryMinutes = request.UnpaidExpiryMinutes;

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }
}