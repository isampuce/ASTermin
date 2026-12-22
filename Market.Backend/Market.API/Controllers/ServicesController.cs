using Market.Application.Modules.Catalog.Services.Commands.Create;
using Market.Application.Modules.Catalog.Services.Commands.Delete;
using Market.Application.Modules.Catalog.Services.Commands.Update;
using Market.Application.Modules.Catalog.Services.Queries.GetById;
using Market.Application.Modules.Catalog.Services.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ServicesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListServicesQueryDto>> List(
        [FromQuery] ListServicesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetServiceByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetServiceByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateServiceCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateServiceCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteServiceCommand { Id = id }, ct);
    }
}