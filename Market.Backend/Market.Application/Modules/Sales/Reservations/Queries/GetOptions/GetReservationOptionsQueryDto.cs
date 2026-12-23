namespace Market.Application.Modules.Sales.Reservations.Queries.GetOptions;

public sealed class GetReservationOptionsQueryDto
{
    public required int DepositPercent { get; init; }
    public required int RefundDeadlineHours { get; init; }
    public required List<ReservationMechanicDto> Mechanics { get; init; }
}

public sealed class ReservationMechanicDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Specialization { get; init; }
}