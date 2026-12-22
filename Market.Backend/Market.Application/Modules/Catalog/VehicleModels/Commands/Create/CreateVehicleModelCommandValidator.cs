namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Create;

public sealed class CreateVehicleModelCommandValidator : AbstractValidator<CreateVehicleModelCommand>
{
    public CreateVehicleModelCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(VehicleModelEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {VehicleModelEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.VehicleMakeId)
            .GreaterThan(0).WithMessage("Marka je obavezna.");
    }
}