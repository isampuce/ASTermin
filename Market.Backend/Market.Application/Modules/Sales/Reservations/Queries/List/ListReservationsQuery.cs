using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.List;

public sealed class ListReservationsQuery : BasePagedQuery<ListReservationsQueryDto>
{
    public ReservationStatusType? Status { get; init; }
}