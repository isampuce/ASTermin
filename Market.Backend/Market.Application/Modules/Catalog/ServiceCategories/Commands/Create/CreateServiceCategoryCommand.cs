namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Create;

public sealed class CreateServiceCategoryCommand : IRequest<int>
{
    public required string Name { get; set; }
    public bool IsEnabled { get; set; } = true;
}