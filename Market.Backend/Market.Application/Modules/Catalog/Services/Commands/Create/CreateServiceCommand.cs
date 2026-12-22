namespace Market.Application.Modules.Catalog.Services.Commands.Create;

public sealed class CreateServiceCommand : IRequest<int>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public int ServiceCategoryId { get; set; }
    public bool IsEnabled { get; set; } = true;
}