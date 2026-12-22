using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a model of a vehicle make, for example Golf 7.
/// </summary>
public class VehicleModelEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int VehicleMakeId { get; set; }
    public VehicleMakeEntity? VehicleMake { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 100;
    }
}