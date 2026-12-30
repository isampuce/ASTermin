using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.List;

public sealed class ListReservationsQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<ListReservationsQuery, PageResult<ListReservationsQueryDto>>
{
    public async Task<PageResult<ListReservationsQueryDto>> Handle(
        ListReservationsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Users can see only their own reservations
        var query = context.Reservations
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (request.Status is not null)
            query = query.Where(x => x.Status == request.Status);

        var result = query
            .OrderByDescending(x => x.StartsAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListReservationsQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                StartsAtUtc = x.StartsAtUtc,
                EndsAtUtc = x.EndsAtUtc,
                Status = x.Status,
                VehicleName = x.Vehicle!.VehicleModel!.VehicleMake!.Name + " " + x.Vehicle.VehicleModel.Name,
                LicensePlate = x.Vehicle.LicensePlate,
                MechanicName = x.Mechanic!.User!.Firstname + " " + x.Mechanic.User.Lastname,
                Services = x.Items.OrderBy(i => i.ServiceName).Select(i => i.ServiceName).ToList(),
                TotalAmount = x.TotalAmount,
                DepositAmount = x.DepositAmount,
                PaidAmount = x.Payments
                    .Where(p => p.Status == PaymentStatusType.Paid)
                    .Select(p => (decimal?)p.Amount)
                    .FirstOrDefault(),
                PaidCurrencySymbol = x.Payments
                    .Where(p => p.Status == PaymentStatusType.Paid)
                    .Select(p => p.Currency!.Symbol)
                    .FirstOrDefault(),
                ImageUrls = x.Images.OrderBy(i => i.Id).Select(i => i.ImageUrl).ToList()
            });

        return await PageResult<ListReservationsQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}