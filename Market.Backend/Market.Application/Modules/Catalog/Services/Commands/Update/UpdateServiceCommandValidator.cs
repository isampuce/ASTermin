namespace Market.Application.Modules.Catalog.Services.Commands.Update;

public sealed class UpdateServiceCommandValidator : AbstractValidator<UpdateServiceCommand>
{
    public UpdateServiceCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(ServiceEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {ServiceEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(ServiceEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {ServiceEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.DurationMinutes)
            .InclusiveBetween(ServiceEntity.Constraints.MinDurationMinutes, ServiceEntity.Constraints.MaxDurationMinutes)
            .WithMessage($"Trajanje mora biti od {ServiceEntity.Constraints.MinDurationMinutes} do {ServiceEntity.Constraints.MaxDurationMinutes} minuta.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Cijena mora biti veća od nule.");

        RuleFor(x => x.ServiceCategoryId)
            .GreaterThan(0).WithMessage("Kategorija je obavezna.");
    }
}