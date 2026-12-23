namespace Market.Application.Modules.Catalog.WorkshopSettings.Commands.Update;

public sealed class UpdateWorkshopSettingsCommand : IRequest<Unit>
{
    public required int DepositPercent { get; set; }
    public required int RefundDeadlineHours { get; set; }
    public required TimeOnly ReminderTime { get; set; }
    public required int UnpaidExpiryMinutes { get; set; }
}