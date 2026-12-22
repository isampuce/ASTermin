using Market.Application.Modules.Catalog.VehicleMakes.Commands.Create;
using Market.Application.Modules.Catalog.VehicleMakes.Commands.Delete;
using Market.Application.Modules.Catalog.VehicleMakes.Commands.Update;
using Market.Application.Modules.Catalog.VehicleMakes.Queries.GetById;
using Market.Application.Modules.Catalog.VehicleMakes.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class VehicleMakesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListVehicleMakesQueryDto>> List(
        [FromQuery] ListVehicleMakesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetVehicleMakeByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetVehicleMakeByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateVehicleMakeCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateVehicleMakeCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteVehicleMakeCommand { Id = id }, ct);
    }
}