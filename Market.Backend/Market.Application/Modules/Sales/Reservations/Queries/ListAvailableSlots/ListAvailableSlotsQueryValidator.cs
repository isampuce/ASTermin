namespace Market.Application.Modules.Sales.Reservations.Queries.ListAvailableSlots;

public sealed class ListAvailableSlotsQueryValidator : AbstractValidator<ListAvailableSlotsQuery>
{
    public ListAvailableSlotsQueryValidator()
    {
        RuleFor(x => x.MechanicId)
            .GreaterThan(0).WithMessage("Mehaničar je obavezan.");

        RuleFor(x => x.ServiceIds)
            .NotEmpty().WithMessage("Izaberite bar jednu uslugu.");

        RuleFor(x => x.FromDate)
            .InclusiveBetween(new DateOnly(2026, 1, 1), new DateOnly(2100, 1, 1))
            .WithMessage("Datum nije ispravan.");
    }
}