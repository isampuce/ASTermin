using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Common;

public static class PaymentCompletion
{
    /// <summary>
    /// Saves the result of a successful payment. The payment must be loaded with its reservation.
    /// </summary>
    public static async Task MarkAsPaidAsync(
        IAppDbContext context, PaymentEntity payment, PaymentSession session, DateTime nowUtc, CancellationToken ct)
    {
        payment.Status = PaymentStatusType.Paid;
        payment.StripePaymentIntentId = session.PaymentIntentId;
        payment.PaidAtUtc = nowUtc;

        // The payment was created in EUR, but the client chose KM on the payment page
        if (session.PaidInBam is not null)
        {
            payment.CurrencyId = await context.Currencies
                .Where(x => x.Code == PaymentCurrencies.Bam)
                .Select(x => x.Id)
                .SingleAsync(ct);

            payment.Amount = session.PaidInBam.Value;
            payment.ExchangeRate = 1;
            payment.AmountInBam = session.PaidInBam.Value;
        }

        // Now the workshop has to confirm the reservation
        if (payment.Reservation!.Status == ReservationStatusType.AwaitingPayment)
            payment.Reservation.Status = ReservationStatusType.Pending;

        await context.SaveChangesAsync(ct);
    }
}