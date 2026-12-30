using Market.Application.Modules.Sales.Reservations.Common;

namespace Market.Application.Modules.Sales.Reservations.Commands.StartPayment;

public sealed class StartPaymentCommandValidator : AbstractValidator<StartPaymentCommand>
{
    public StartPaymentCommandValidator()
    {
        RuleFor(x => x.CurrencyCode)
            .Must(x => PaymentCurrencies.All.Contains(x))
            .WithMessage("Kapara se može platiti samo u KM ili EUR.");
    }
}