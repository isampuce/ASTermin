using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Common;

public static class PaymentCompletion
{
    /// <summary>
    /// Saves the result of a successful payment. The payment must be loaded with its reservation.
    /// </summary>
    public static void MarkAsPaid(PaymentEntity payment, PaymentSession session, DateTime nowUtc)
    {
        payment.Status = PaymentStatusType.Paid;
        payment.StripePaymentIntentId = session.PaymentIntentId;
        payment.PaidAtUtc = nowUtc;

        // Now the workshop has to confirm the reservation
        if (payment.Reservation!.Status == ReservationStatusType.AwaitingPayment)
            payment.Reservation.Status = ReservationStatusType.Pending;
    }
}