using Market.Application.Modules.Sales.Reservations.Commands.Create;
using Market.Application.Modules.Sales.Reservations.Queries.GetOptions;
using Market.Application.Modules.Sales.Reservations.Queries.List;
using Market.Application.Modules.Sales.Reservations.Queries.ListAvailableSlots;


namespace Market.API.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class ReservationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListReservationsQueryDto>> List(
        [FromQuery] ListReservationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("options")]
    public async Task<GetReservationOptionsQueryDto> GetOptions(CancellationToken ct)
    {
        return await sender.Send(new GetReservationOptionsQuery(), ct);
    }
    [HttpGet("available-slots")]
    public async Task<List<AvailableDayDto>> ListAvailableSlots(
    [FromQuery] ListAvailableSlotsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateReservationCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(List), new { id });
    }
}