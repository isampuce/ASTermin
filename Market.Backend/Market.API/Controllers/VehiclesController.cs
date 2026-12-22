using Market.Application.Modules.Catalog.Vehicles.Commands.Create;
using Market.Application.Modules.Catalog.Vehicles.Commands.Delete;
using Market.Application.Modules.Catalog.Vehicles.Commands.Update;
using Market.Application.Modules.Catalog.Vehicles.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class VehiclesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListVehiclesQueryDto>> List(
        [FromQuery] ListVehiclesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateVehicleCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(List), new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateVehicleCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteVehicleCommand { Id = id }, ct);
    }
}