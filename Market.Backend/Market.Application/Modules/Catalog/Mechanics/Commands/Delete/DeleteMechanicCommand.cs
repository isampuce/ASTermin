namespace Market.Application.Modules.Catalog.Mechanics.Commands.Delete;

public sealed class DeleteMechanicCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}