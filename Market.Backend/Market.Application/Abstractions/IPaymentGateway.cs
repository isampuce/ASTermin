namespace Market.Application.Abstractions;

/// <summary>
/// Online card payments. Handlers do not know that Stripe is used.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Creates a payment page for the given amount and currency.
    /// </summary>
    Task<PaymentSession> CreateSessionAsync(
        string referenceNumber, decimal amount, string currencyCode, CancellationToken ct);

    Task<PaymentSession> GetSessionAsync(string sessionId, CancellationToken ct);

    /// <summary>
    /// Closes a payment page, so it can't be used for payment anymore.
    /// </summary>
    Task<PaymentSession> ExpireSessionAsync(string sessionId, CancellationToken ct);
}

/// <summary>
/// Payment page. Url is null when the page is no longer open.
/// </summary>
public sealed record PaymentSession(
    string Id, string? Url, bool IsPaid, string? PaymentIntentId, decimal? PaidInBam);