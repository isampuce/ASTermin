namespace Market.Application.Modules.Catalog.WorkshopSettings.Commands.Update;

public sealed class UpdateWorkshopSettingsCommandValidator : AbstractValidator<UpdateWorkshopSettingsCommand>
{
    public UpdateWorkshopSettingsCommandValidator()
    {
        RuleFor(x => x.DepositPercent)
            .InclusiveBetween(
                WorkshopSettingsEntity.Constraints.MinDepositPercent,
                WorkshopSettingsEntity.Constraints.MaxDepositPercent)
            .WithMessage("Kapara mora biti između {From} i {To} posto.");

        RuleFor(x => x.RefundDeadlineHours)
            .InclusiveBetween(0, WorkshopSettingsEntity.Constraints.MaxRefundDeadlineHours)
            .WithMessage("Rok za povrat novca mora biti između {From} i {To} sati.");

        RuleFor(x => x.UnpaidExpiryMinutes)
            .InclusiveBetween(
                WorkshopSettingsEntity.Constraints.MinUnpaidExpiryMinutes,
                WorkshopSettingsEntity.Constraints.MaxUnpaidExpiryMinutes)
            .WithMessage("Rok za plaćanje mora biti između {From} i {To} minuta.");
    }
}