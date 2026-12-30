namespace Market.Application.Modules.Sales.Reservations.Commands.StartPayment;

/// <summary>
/// Creates a payment page for the deposit and returns its URL.
/// </summary>
public sealed class StartPaymentCommand : IRequest<StartPaymentCommandDto>
{
    public int ReservationId { get; set; }
    public required string CurrencyCode { get; set; }
}

public sealed class StartPaymentCommandDto
{
    public required string Url { get; init; }
}