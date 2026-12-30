using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Shared.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Market.Infrastructure.Payments;

public sealed class StripePaymentGateway(
    IOptions<StripeOptions> stripeOptions,
    IOptions<FrontendOptions> frontendOptions,
    ILogger<StripePaymentGateway> logger)
    : IPaymentGateway
{
        public Task<PaymentSession> CreateSessionAsync(
        string referenceNumber, decimal amount, string currencyCode, CancellationToken ct)
    {
        var frontendUrl = frontendOptions.Value.BaseUrl.TrimEnd('/');

        var options = new SessionCreateOptions
        {
            Mode = "payment",
            // The client can choose between EUR and the local currency on the payment page
            AdaptivePricing = new SessionAdaptivePricingOptions { Enabled = true },
            ClientReferenceId = referenceNumber,
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = currencyCode.ToLowerInvariant(),
                        // Stripe expects the amount in the smallest unit (12.50 KM = 1250)
                        UnitAmount = decimal.ToInt64(amount * 100),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"Kapara za rezervaciju {referenceNumber}"
                        }
                    }
                }
            ],
            // Stripe replaces {CHECKOUT_SESSION_ID} with the real id
            SuccessUrl = frontendUrl + "/client/payment-result?sessionId={CHECKOUT_SESSION_ID}",
            CancelUrl = frontendUrl + "/client/reservations"
        };

        return SendAsync(service => service.CreateAsync(options, cancellationToken: ct));
    }

    public Task<PaymentSession> GetSessionAsync(string sessionId, CancellationToken ct)
    {
        return SendAsync(service => service.GetAsync(sessionId, cancellationToken: ct));
    }

    public Task<PaymentSession> ExpireSessionAsync(string sessionId, CancellationToken ct)
    {
        return SendAsync(service => service.ExpireAsync(sessionId, cancellationToken: ct));
    }

    private async Task<PaymentSession> SendAsync(Func<SessionService, Task<Session>> send)
    {
        var secretKey = stripeOptions.Value.SecretKey;

        if (string.IsNullOrWhiteSpace(secretKey))
            throw new MarketConflictException("Plaćanje karticom nije podešeno.");

        try
        {
            var session = await send(new SessionService(new StripeClient(secretKey)));

            // The currency and the amount that the client chose on the payment page
            var chosen = session.PresentmentDetails;

            return new PaymentSession(
                session.Id,
                session.Url,
                session.PaymentStatus == "paid",
                              session.PaymentIntentId,
                chosen?.PresentmentCurrency == "bam" ? chosen.PresentmentAmount / 100m : null);
        }
        catch (Exception ex) when (ex is StripeException or HttpRequestException)
        {
            // The client gets a simple message, the details are in the log
            logger.LogError(ex, "Stripe request failed.");
            throw new MarketConflictException("Plaćanje trenutno nije dostupno. Pokušajte kasnije.");
        }
    }
}