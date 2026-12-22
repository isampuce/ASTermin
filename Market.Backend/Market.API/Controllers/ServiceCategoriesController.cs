using Market.Application.Modules.Catalog.ServiceCategories.Commands.Create;
using Market.Application.Modules.Catalog.ServiceCategories.Commands.Delete;
using Market.Application.Modules.Catalog.ServiceCategories.Commands.Update;
using Market.Application.Modules.Catalog.ServiceCategories.Queries.GetById;
using Market.Application.Modules.Catalog.ServiceCategories.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ServiceCategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListServiceCategoriesQueryDto>> List(
        [FromQuery] ListServiceCategoriesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetServiceCategoryByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetServiceCategoryByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateServiceCategoryCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateServiceCategoryCommand command, CancellationToken ct)
    {
        // The id from the route is the one we trust
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteServiceCategoryCommand { Id = id }, ct);
    }
}