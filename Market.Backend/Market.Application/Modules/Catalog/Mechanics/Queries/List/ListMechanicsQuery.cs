namespace Market.Application.Modules.Catalog.Mechanics.Queries.List;

public sealed class ListMechanicsQuery : BasePagedQuery<ListMechanicsQueryDto>
{
    public string? Search { get; init; }
}