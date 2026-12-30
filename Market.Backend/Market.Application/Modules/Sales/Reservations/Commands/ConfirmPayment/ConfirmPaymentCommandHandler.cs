using Market.Application.Modules.Sales.Reservations.Common;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.ConfirmPayment;

public sealed class ConfirmPaymentCommandHandler(
    IAppDbContext context,
    IAppCurrentUser currentUser,
    IPaymentGateway paymentGateway,
    TimeProvider timeProvider)
    : IRequestHandler<ConfirmPaymentCommand, ConfirmPaymentCommandDto>
{
    public async Task<ConfirmPaymentCommandDto> Handle(ConfirmPaymentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var payment = await context.Payments
            .Include(x => x.Reservation)
            .FirstOrDefaultAsync(x => x.StripeSessionId == request.SessionId
                && x.Reservation!.UserId == userId, ct);

        if (payment is null)
            throw new MarketNotFoundException("Plaćanje nije pronađeno.");

        // If the page is refreshed, the payment is already saved
        if (payment.Status == PaymentStatusType.Pending)
        {
            // The browser can't be trusted, so we ask Stripe if the deposit is really paid
            var session = await paymentGateway.GetSessionAsync(payment.StripeSessionId, ct);

            if (session.IsPaid)
            {
                PaymentCompletion.MarkAsPaid(payment, session, timeProvider.GetUtcNow().UtcDateTime);
                await context.SaveChangesAsync(ct);
            }
        }

        return new ConfirmPaymentCommandDto
        {
            IsPaid = payment.Status == PaymentStatusType.Paid,
            ReferenceNumber = payment.Reservation!.ReferenceNumber
        };
    }
}