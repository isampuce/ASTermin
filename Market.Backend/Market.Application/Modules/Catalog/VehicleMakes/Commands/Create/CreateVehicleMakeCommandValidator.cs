namespace Market.Application.Modules.Catalog.VehicleMakes.Commands.Create;

public sealed class CreateVehicleMakeCommandValidator
    : AbstractValidator<CreateVehicleMakeCommand>
{
    public CreateVehicleMakeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(VehicleMakeEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {VehicleMakeEntity.Constraints.NameMaxLength} znakova.");
    }
}