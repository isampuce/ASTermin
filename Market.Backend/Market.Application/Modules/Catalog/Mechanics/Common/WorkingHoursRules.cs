namespace Market.Application.Modules.Catalog.Mechanics.Common;

public static class WorkingHoursRules
{
    /// <summary>
    /// The same rules are used when a mechanic is created and updated.
    /// </summary>
    public static IRuleBuilderOptions<T, List<MechanicWorkingHourItem>> ValidWorkingHours<T>(
        this IRuleBuilderInitial<T, List<MechanicWorkingHourItem>> rule)
    {
        return rule
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Radno vrijeme je obavezno.")
            .Must(hours => hours.All(x => x is not null && Enum.IsDefined(x.DayOfWeek)))
            .WithMessage("Dan u sedmici nije ispravan.")
            .Must(hours => hours.Select(x => x.DayOfWeek).Distinct().Count() == hours.Count)
            .WithMessage("Svaki dan se može unijeti samo jednom.")
            .Must(hours => hours.All(x => x.StartTime < x.EndTime))
            .WithMessage("Početak radnog vremena mora biti prije kraja.");
    }
}