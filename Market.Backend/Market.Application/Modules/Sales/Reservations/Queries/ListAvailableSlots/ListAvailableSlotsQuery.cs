namespace Market.Application.Modules.Sales.Reservations.Queries.ListAvailableSlots;

/// <summary>
/// Free appointments of one mechanic for seven days, starting from FromDate.
/// </summary>
public sealed class ListAvailableSlotsQuery : IRequest<List<AvailableDayDto>>
{
    public int MechanicId { get; init; }
    public List<int> ServiceIds { get; init; } = [];
    public DateOnly FromDate { get; init; }
}