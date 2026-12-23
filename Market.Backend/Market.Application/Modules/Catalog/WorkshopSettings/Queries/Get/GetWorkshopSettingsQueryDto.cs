namespace Market.Application.Modules.Catalog.WorkshopSettings.Queries.Get;

public sealed class GetWorkshopSettingsQueryDto
{
    public required int DepositPercent { get; init; }
    public required int RefundDeadlineHours { get; init; }
    public required TimeOnly ReminderTime { get; init; }
    public required int UnpaidExpiryMinutes { get; init; }
}