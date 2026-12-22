namespace Market.Application.Modules.Catalog.VehicleModels.Commands.Update;

public sealed class UpdateVehicleModelCommandValidator : AbstractValidator<UpdateVehicleModelCommand>
{
    public UpdateVehicleModelCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(VehicleModelEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {VehicleModelEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.VehicleMakeId)
            .GreaterThan(0).WithMessage("Marka je obavezna.");
    }
}