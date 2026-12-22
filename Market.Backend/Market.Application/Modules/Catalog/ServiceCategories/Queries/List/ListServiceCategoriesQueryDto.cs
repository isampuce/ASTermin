namespace Market.Application.Modules.Catalog.ServiceCategories.Queries.List;

public sealed class ListServiceCategoriesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required bool IsEnabled { get; init; }
}