using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Commands.Update;

public sealed class UpdateMechanicCommandValidator : AbstractValidator<UpdateMechanicCommand>
{
    public UpdateMechanicCommandValidator()
    {
        RuleFor(x => x.Firstname)
            .NotEmpty().WithMessage("Ime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.FirstnameMaxLength)
            .WithMessage($"Ime može imati najviše {MarketUserEntity.Constraints.FirstnameMaxLength} znakova.");

        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("Prezime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.LastnameMaxLength)
            .WithMessage($"Prezime može imati najviše {MarketUserEntity.Constraints.LastnameMaxLength} znakova.");

        RuleFor(x => x.Phone)
            .MaximumLength(MechanicEntity.Constraints.PhoneMaxLength)
            .WithMessage($"Telefon može imati najviše {MechanicEntity.Constraints.PhoneMaxLength} znakova.");

        RuleFor(x => x.Specialization)
            .MaximumLength(MechanicEntity.Constraints.SpecializationMaxLength)
            .WithMessage($"Specijalnost može imati najviše {MechanicEntity.Constraints.SpecializationMaxLength} znakova.");

        RuleFor(x => x.WorkingHours)
            .ValidWorkingHours();
    }
}