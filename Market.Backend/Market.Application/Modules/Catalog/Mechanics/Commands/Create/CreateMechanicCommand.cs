using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Commands.Create;

public sealed class CreateMechanicCommand : IRequest<int>
{
    public required string Firstname { get; set; }
    public required string Lastname { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public required List<MechanicWorkingHourItem> WorkingHours { get; set; }
}