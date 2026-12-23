using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Represents one service in a reservation.
/// Name, price and duration are copied, so later changes of the service do not change old reservations.
/// </summary>
public class ReservationItemEntity : BaseEntity
{
    public int ReservationId { get; set; }
    public ReservationEntity? Reservation { get; set; }

    public int ServiceId { get; set; }
    public ServiceEntity? Service { get; set; }

    public required string ServiceName { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
}