using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

public sealed class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("Vozilo je obavezno.");

        RuleFor(x => x.MechanicId)
            .GreaterThan(0).WithMessage("Mehaničar je obavezan.");

        RuleFor(x => x.ServiceIds)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Izaberite bar jednu uslugu.")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Ista usluga se ne može izabrati dva puta.");

        RuleFor(x => x.StartTime)
            .Must(x => x.Ticks % TimeSpan.FromMinutes(30).Ticks == 0)
            .WithMessage("Termin mora početi na puni sat ili na pola sata.");

        RuleFor(x => x.ProblemDescription)
            .MaximumLength(ReservationEntity.Constraints.ProblemDescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {ReservationEntity.Constraints.ProblemDescriptionMaxLength} znakova.");
    }
}