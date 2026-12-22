namespace Market.Application.Modules.Catalog.Services.Queries.GetById;

public sealed class GetServiceByIdQuery : IRequest<GetServiceByIdQueryDto>
{
    public required int Id { get; set; }
}