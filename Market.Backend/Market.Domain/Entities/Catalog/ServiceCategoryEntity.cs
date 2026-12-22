using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents a category of workshop services.
/// </summary>
public class ServiceCategoryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 100;
    }
}