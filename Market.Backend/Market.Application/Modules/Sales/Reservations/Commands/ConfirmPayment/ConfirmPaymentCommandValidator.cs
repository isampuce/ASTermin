using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.ConfirmPayment;

public sealed class ConfirmPaymentCommandValidator : AbstractValidator<ConfirmPaymentCommand>
{
    public ConfirmPaymentCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Oznaka plaćanja je obavezna.")
            .MaximumLength(PaymentEntity.Constraints.StripeIdMaxLength)
            .WithMessage("Oznaka plaćanja nije ispravna.");
    }
}