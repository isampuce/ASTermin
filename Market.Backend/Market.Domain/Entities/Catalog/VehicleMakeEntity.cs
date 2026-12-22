using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a vehicle make, for example Volkswagen.
/// </summary>
public class VehicleMakeEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int NameMaxLength = 100;
    }
}