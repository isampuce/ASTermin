using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Represents a booked appointment in the workshop.
/// </summary>
public class ReservationEntity : BaseEntity
{
    public required string ReferenceNumber { get; set; }

    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public int VehicleId { get; set; }
    public VehicleEntity? Vehicle { get; set; }

    public int MechanicId { get; set; }
    public MechanicEntity? Mechanic { get; set; }

    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }

    public ReservationStatusType Status { get; set; }

    public string? ProblemDescription { get; set; }

    /// <summary>
    /// Sum of all services in KM.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Deposit in KM. It does not change if the settings are changed later.
    /// </summary>
    public decimal DepositAmount { get; set; }

    public ICollection<ReservationItemEntity> Items { get; set; } = [];
    public ICollection<ReservationImageEntity> Images { get; set; } = [];
    public ICollection<PaymentEntity> Payments { get; set; } = [];

    public static class Constraints
    {
        public const int ReferenceNumberMaxLength = 30;
        public const int ProblemDescriptionMaxLength = 1000;
    }
}