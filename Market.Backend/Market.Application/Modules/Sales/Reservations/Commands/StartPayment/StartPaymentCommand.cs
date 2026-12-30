namespace Market.Application.Modules.Sales.Reservations.Commands.StartPayment;

/// <summary>
/// Creates a payment page for the deposit and returns its URL.
/// </summary>
public sealed class StartPaymentCommand : IRequest<StartPaymentCommandDto>
{
    public int ReservationId { get; init; }
}

public sealed class StartPaymentCommandDto
{
    public required string Url { get; init; }
}