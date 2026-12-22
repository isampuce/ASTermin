namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Update;

public sealed class UpdateServiceCategoryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required bool IsEnabled { get; set; }
}