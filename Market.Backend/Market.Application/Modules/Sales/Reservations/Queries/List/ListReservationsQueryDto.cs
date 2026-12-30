using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.List;

public sealed class ListReservationsQueryDto
{
    public required int Id { get; init; }
    public required string ReferenceNumber { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }
    public required ReservationStatusType Status { get; init; }
    public required string VehicleName { get; init; }
    public required string LicensePlate { get; init; }
    public required string MechanicName { get; init; }
    public required List<string> Services { get; init; }
    public required decimal TotalAmount { get; init; }
    public required decimal DepositAmount { get; init; }

    // Null until the deposit is paid
    public required decimal? PaidAmount { get; init; }
    public required string? PaidCurrencySymbol { get; init; }

    public required List<string> ImageUrls { get; init; }
}