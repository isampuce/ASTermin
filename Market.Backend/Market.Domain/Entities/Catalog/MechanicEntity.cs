using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a mechanic who works in the workshop. Name and email are stored in the user account.
/// </summary>
public class MechanicEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public string? Phone { get; set; }
    public string? Specialization { get; set; }

    /// <summary>
    /// Clients can book only active mechanics.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Increased with every new reservation, so two clients cannot book the same time at once.
    /// </summary>
    public int BookingVersion { get; set; }

    public ICollection<MechanicWorkingHourEntity> WorkingHours { get; set; } = [];

    public static class Constraints
    {
        public const int PhoneMaxLength = 30;
        public const int SpecializationMaxLength = 150;
    }
}