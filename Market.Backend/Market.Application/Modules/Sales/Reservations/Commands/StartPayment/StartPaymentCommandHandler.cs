using Market.Application.Modules.Sales.Reservations.Common;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.StartPayment;

public sealed class StartPaymentCommandHandler(
    IAppDbContext context,
    IAppCurrentUser currentUser,
    IPaymentGateway paymentGateway,
    TimeProvider timeProvider)
    : IRequestHandler<StartPaymentCommand, StartPaymentCommandDto>
{
    public async Task<StartPaymentCommandDto> Handle(StartPaymentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Clients can pay only for their own reservations
        var reservation = await context.Reservations
            .FirstOrDefaultAsync(x => x.Id == request.ReservationId && x.UserId == userId, ct);

        if (reservation is null)
            throw new MarketNotFoundException("Rezervacija nije pronađena.");

        if (reservation.Status != ReservationStatusType.AwaitingPayment)
            throw new MarketConflictException("Za ovu rezervaciju se ne čeka uplata.");

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        if (reservation.StartsAtUtc <= nowUtc)
            throw new MarketConflictException("Termin je već prošao.");

        var openUrl = await CheckLastPaymentAsync(reservation.Id, nowUtc, ct);

        if (openUrl is not null)
            return new StartPaymentCommandDto { Url = openUrl };

        // The amount comes from the database, never from the browser
        var session = await paymentGateway
            .CreateSessionAsync(reservation.ReferenceNumber, reservation.DepositAmount, ct);

        context.Payments.Add(new PaymentEntity
        {
            ReservationId = reservation.Id,
            Amount = reservation.DepositAmount,
            Status = PaymentStatusType.Pending,
            StripeSessionId = session.Id
        });

        await context.SaveChangesAsync(ct);

        return new StartPaymentCommandDto { Url = session.Url! };
    }

    /// <summary>
    /// The client may have already opened the payment page. Using the same page again prevents a double payment.
    /// </summary>
    private async Task<string?> CheckLastPaymentAsync(int reservationId, DateTime nowUtc, CancellationToken ct)
    {
        var payment = await context.Payments
            .Include(x => x.Reservation)
            .Where(x => x.ReservationId == reservationId)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (payment is null)
            return null;

        var session = await paymentGateway.GetSessionAsync(payment.StripeSessionId, ct);

        // The client paid, but closed the browser before returning to our page
        if (session.IsPaid)
        {
            PaymentCompletion.MarkAsPaid(payment, session, nowUtc);
            await context.SaveChangesAsync(ct);

            throw new MarketConflictException("Kapara je već plaćena.");
        }

        return session.Url;
    }
}