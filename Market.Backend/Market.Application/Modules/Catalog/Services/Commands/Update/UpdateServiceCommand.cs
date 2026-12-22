namespace Market.Application.Modules.Catalog.Services.Commands.Update;

public sealed class UpdateServiceCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required int DurationMinutes { get; set; }
    public required decimal Price { get; set; }
    public required int ServiceCategoryId { get; set; }
    public required bool IsEnabled { get; set; }
}