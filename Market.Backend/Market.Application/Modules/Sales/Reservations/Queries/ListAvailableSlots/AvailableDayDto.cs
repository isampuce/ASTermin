namespace Market.Application.Modules.Sales.Reservations.Queries.ListAvailableSlots;

public sealed class AvailableDayDto
{
    public required DateOnly Date { get; init; }
    public required List<TimeOnly> Slots { get; init; }
}