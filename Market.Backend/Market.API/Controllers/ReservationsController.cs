using Market.Application.Modules.Sales.Reservations.Commands.ConfirmPayment;
using Market.Application.Modules.Sales.Reservations.Commands.Create;
using Market.Application.Modules.Sales.Reservations.Commands.StartPayment;
using Market.Application.Modules.Sales.Reservations.Commands.UploadImage;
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

    [HttpPost("{id:int}/images")]
    [RequestSizeLimit(UploadReservationImageCommand.MaxRequestSizeBytes)]
    public async Task<ActionResult<int>> UploadImage(int id, IFormFile? file, CancellationToken ct)
    {
        using var content = new MemoryStream();

        if (file is not null)
            await file.CopyToAsync(content, ct);

        var imageId = await sender.Send(new UploadReservationImageCommand
        {
            ReservationId = id,
            Content = content.ToArray(),
            ContentType = file?.ContentType ?? string.Empty
        }, ct);

        return CreatedAtAction(nameof(List), new { id = imageId });
    }

    [HttpPost("{id:int}/payment")]
    public async Task<StartPaymentCommandDto> StartPayment(
        int id, StartPaymentCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.ReservationId = id;
        return await sender.Send(command, ct);
    }

    [HttpPost("confirm-payment")]
    public async Task<ConfirmPaymentCommandDto> ConfirmPayment(ConfirmPaymentCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }
}