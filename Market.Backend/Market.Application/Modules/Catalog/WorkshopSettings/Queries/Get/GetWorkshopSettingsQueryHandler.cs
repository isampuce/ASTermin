namespace Market.Application.Modules.Catalog.WorkshopSettings.Queries.Get;

public sealed class GetWorkshopSettingsQueryHandler(IAppDbContext context)
    : IRequestHandler<GetWorkshopSettingsQuery, GetWorkshopSettingsQueryDto>
{
    public async Task<GetWorkshopSettingsQueryDto> Handle(
        GetWorkshopSettingsQuery request, CancellationToken ct)
    {
        // There is only one settings record, it is added by the migration
        return await context.WorkshopSettings
            .AsNoTracking()
            .Select(x => new GetWorkshopSettingsQueryDto
            {
                DepositPercent = x.DepositPercent,
                RefundDeadlineHours = x.RefundDeadlineHours,
                ReminderTime = x.ReminderTime,
                UnpaidExpiryMinutes = x.UnpaidExpiryMinutes
            })
            .SingleAsync(ct);
    }
}