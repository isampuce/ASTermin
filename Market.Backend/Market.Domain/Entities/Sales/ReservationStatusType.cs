namespace Market.Domain.Entities.Sales;

/// <summary>
/// Defines possible states of a reservation.
/// </summary>
public enum ReservationStatusType
{
    // The deposit is not paid yet, but the time is already taken
    AwaitingPayment = 1,

    // The deposit is paid, the workshop has to confirm the reservation
    Pending = 2,

    Confirmed = 3,
    Rejected = 4,
    Cancelled = 5,
    InProgress = 6,
    Completed = 7,

    // The client has picked up the vehicle
    PickedUp = 8
}