using Market.Application.Modules.Catalog.Mechanics.Commands.Create;
using Market.Application.Modules.Catalog.Mechanics.Commands.Delete;
using Market.Application.Modules.Catalog.Mechanics.Commands.Update;
using Market.Application.Modules.Catalog.Mechanics.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Authorize(Policy = PolicyNames.Admin)]
[Route("[controller]")]
public class MechanicsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListMechanicsQueryDto>> List(
        [FromQuery] ListMechanicsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateMechanicCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(List), new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateMechanicCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteMechanicCommand { Id = id }, ct);
    }
}