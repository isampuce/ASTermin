using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Queries.List;

public sealed class ListMechanicsQueryDto
{
    public required int Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required string Email { get; init; }
    public required string? Phone { get; init; }
    public required string? Specialization { get; init; }
    public required bool IsActive { get; init; }
    public required List<MechanicWorkingHourItem> WorkingHours { get; init; }
}