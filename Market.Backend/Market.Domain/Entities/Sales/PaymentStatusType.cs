namespace Market.Domain.Entities.Sales;

public enum PaymentStatusType
{
    // The client was sent to the payment page
    Pending = 1,

    Paid = 2,

    // The payment page is closed and can't be used anymore
    Expired = 3
}