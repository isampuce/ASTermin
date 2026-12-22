namespace Market.Application.Modules.Catalog.ServiceCategories.Queries.List;

public sealed class ListServiceCategoriesQuery : BasePagedQuery<ListServiceCategoriesQueryDto>
{
    public string? Search { get; init; }
    public bool? OnlyEnabled { get; init; }
}