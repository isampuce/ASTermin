namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Update;

public sealed class UpdateVehicleMakeCommandValidator
    : AbstractValidator<UpdateVehicleMakeCommand>
{
    public UpdateVehicleMakeCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(VehicleMakeEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {VehicleMakeEntity.Constraints.NameMaxLength} znakova.");
    }
}