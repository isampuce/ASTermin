using Market.Application.Modules.Catalog.WorkshopSettings.Commands.Update;
using Market.Application.Modules.Catalog.WorkshopSettings.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Authorize(Policy = PolicyNames.Admin)]
[Route("[controller]")]
public class WorkshopSettingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<GetWorkshopSettingsQueryDto> Get(CancellationToken ct)
    {
        return await sender.Send(new GetWorkshopSettingsQuery(), ct);
    }

    [HttpPut]
    public async Task Update(UpdateWorkshopSettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }
}