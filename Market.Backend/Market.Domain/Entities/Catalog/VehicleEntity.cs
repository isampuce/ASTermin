using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a vehicle that belongs to a client.
/// </summary>
public class VehicleEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public int VehicleModelId { get; set; }
    public VehicleModelEntity? VehicleModel { get; set; }

    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int LicensePlateMaxLength = 20;
        public const int MinYear = 1950;
    }
}