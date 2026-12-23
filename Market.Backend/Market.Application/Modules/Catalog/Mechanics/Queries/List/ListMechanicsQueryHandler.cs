using Market.Application.Modules.Catalog.Mechanics.Common;

namespace Market.Application.Modules.Catalog.Mechanics.Queries.List;

public sealed class ListMechanicsQueryHandler(IAppDbContext context)
    : IRequestHandler<ListMechanicsQuery, PageResult<ListMechanicsQueryDto>>
{
    public async Task<PageResult<ListMechanicsQueryDto>> Handle(
        ListMechanicsQuery request, CancellationToken ct)
    {
        var query = context.Mechanics.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x => (x.User!.Firstname + " " + x.User.Lastname).Contains(search)
                || x.User.Email.Contains(search)
                || x.Specialization!.Contains(search));
        }

        var result = query
            .OrderBy(x => x.User!.Lastname)
            .ThenBy(x => x.User!.Firstname)
            .ThenBy(x => x.Id)
            .Select(x => new ListMechanicsQueryDto
            {
                Id = x.Id,
                Firstname = x.User!.Firstname,
                Lastname = x.User.Lastname,
                Email = x.User.Email,
                Phone = x.Phone,
                Specialization = x.Specialization,
                IsActive = x.IsActive,
                WorkingHours = x.WorkingHours
                    .OrderBy(h => h.DayOfWeek)
                    .Select(h => new MechanicWorkingHourItem
                    {
                        DayOfWeek = h.DayOfWeek,
                        StartTime = h.StartTime,
                        EndTime = h.EndTime
                    })
                    .ToList()
            });

        return await PageResult<ListMechanicsQueryDto>.FromQueryableAsync(result, request.Paging, ct);
    }
}