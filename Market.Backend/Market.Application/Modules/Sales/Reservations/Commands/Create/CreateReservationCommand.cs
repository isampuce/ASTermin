namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

public sealed class CreateReservationCommand : IRequest<int>
{
    public required int VehicleId { get; set; }
    public required int MechanicId { get; set; }
    public required List<int> ServiceIds { get; set; }

    // Local date and time in the workshop
    public required DateOnly Date { get; set; }
    public required TimeOnly StartTime { get; set; }

    public string? ProblemDescription { get; set; }
}