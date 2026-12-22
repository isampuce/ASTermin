namespace Market.Application.Modules.Catalog.Services.Queries.List;

public sealed class ListServicesQuery : BasePagedQuery<ListServicesQueryDto>
{
    public string? Search { get; init; }
    public int? ServiceCategoryId { get; init; }
}