using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a service that the workshop offers.
/// </summary>
public class ServiceEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Price in the base currency (BAM).
    /// </summary>
    public decimal Price { get; set; }

    public bool IsEnabled { get; set; }

    public int ServiceCategoryId { get; set; }
    public ServiceCategoryEntity? ServiceCategory { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int DescriptionMaxLength = 1000;
        public const int MinDurationMinutes = 5;
        public const int MaxDurationMinutes = 480;
    }
}