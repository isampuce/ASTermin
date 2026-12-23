using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Commands.Update;

public sealed class UpdateMechanicCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Firstname { get; set; }
    public required string Lastname { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public required bool IsActive { get; set; }
    public required List<MechanicWorkingHourItem> WorkingHours { get; set; }
}