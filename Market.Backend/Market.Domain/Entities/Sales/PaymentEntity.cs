using Market.Domain.Common;
using Market.Domain.Entities.Finance;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Card payment of a reservation deposit. Card data is entered only on the Stripe page.
/// </summary>
public class PaymentEntity : BaseEntity
{
    public int ReservationId { get; set; }
    public ReservationEntity? Reservation { get; set; }

    public int CurrencyId { get; set; }
    public CurrencyEntity? Currency { get; set; }

    /// <summary>
    /// Amount in the currency that the client selected.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// How many KM one unit of the currency was worth at the time of payment.
    /// </summary>
    public decimal ExchangeRate { get; set; }

    public decimal AmountInBam { get; set; }

    public PaymentStatusType Status { get; set; }

    /// <summary>
    /// Id of the Stripe payment page.
    /// </summary>
    public required string StripeSessionId { get; set; }

    /// <summary>
    /// Id of the successful payment, needed for a refund.
    /// </summary>
    public string? StripePaymentIntentId { get; set; }

    public DateTime? PaidAtUtc { get; set; }

    public static class Constraints
    {
        public const int StripeIdMaxLength = 255;
    }
}