using Market.Application.Modules.Catalog.VehicleModels.Commands.Create;
using Market.Application.Modules.Catalog.VehicleModels.Commands.Delete;
using Market.Application.Modules.Catalog.VehicleModels.Commands.Update;
using Market.Application.Modules.Catalog.VehicleModels.Queries.GetById;
using Market.Application.Modules.Catalog.VehicleModels.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class VehicleModelsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListVehicleModelsQueryDto>> List(
        [FromQuery] ListVehicleModelsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetVehicleModelByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetVehicleModelByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateVehicleModelCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateVehicleModelCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteVehicleModelCommand { Id = id }, ct);
    }
}