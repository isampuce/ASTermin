namespace Market.Application.Modules.Catalog.Services.Queries.List;

public sealed class ListServicesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; init; }
    public required int DurationMinutes { get; init; }
    public required decimal Price { get; init; }
    public required int ServiceCategoryId { get; init; }
    public required string ServiceCategoryName { get; init; }
    public required bool IsEnabled { get; init; }
}