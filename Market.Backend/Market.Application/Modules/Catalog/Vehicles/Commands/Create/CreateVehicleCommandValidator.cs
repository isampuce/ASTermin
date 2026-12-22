namespace Market.Application.Modules.Catalog.Vehicles.Commands.Create;

public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        // Next year's models are already sold at the end of this year
        var maxYear = DateTime.UtcNow.Year + 1;

        RuleFor(x => x.VehicleModelId)
            .GreaterThan(0).WithMessage("Model je obavezan.");

        RuleFor(x => x.Year)
            .InclusiveBetween(VehicleEntity.Constraints.MinYear, maxYear)
            .WithMessage($"Godina mora biti od {VehicleEntity.Constraints.MinYear} do {maxYear}.");

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Registarske oznake su obavezne.")
            .MaximumLength(VehicleEntity.Constraints.LicensePlateMaxLength)
            .WithMessage($"Registarske oznake mogu imati najviše {VehicleEntity.Constraints.LicensePlateMaxLength} znakova.");
    }
}