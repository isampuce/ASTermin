namespace Market.Application.Modules.Catalog.Services.Commands.Delete;

public sealed class DeleteServiceCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}