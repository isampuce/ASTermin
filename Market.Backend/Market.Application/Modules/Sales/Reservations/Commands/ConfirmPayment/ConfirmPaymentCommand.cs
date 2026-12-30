namespace Market.Application.Modules.Sales.Reservations.Commands.ConfirmPayment;

/// <summary>
/// Called when the client returns from the payment page. The result is checked with Stripe.
/// </summary>
public sealed class ConfirmPaymentCommand : IRequest<ConfirmPaymentCommandDto>
{
    public required string SessionId { get; set; }
}

public sealed class ConfirmPaymentCommandDto
{
    public required bool IsPaid { get; init; }
    public required string ReferenceNumber { get; init; }
}