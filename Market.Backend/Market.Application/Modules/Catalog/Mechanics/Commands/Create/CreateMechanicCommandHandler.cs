namespace Market.Application.Modules.Catalog.Mechanics.Commands.Create;

public sealed class CreateMechanicCommandHandler(
    IAppDbContext context,
    IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<CreateMechanicCommand, int>
{
    public async Task<int> Handle(CreateMechanicCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await context.Users.AnyAsync(x => x.Email.ToLower() == email, ct))
            throw new MarketConflictException("Email je već registrovan.");

        // Every mechanic gets a user account with the employee role
        var user = new MarketUserEntity
        {
            Firstname = request.Firstname.Trim(),
            Lastname = request.Lastname.Trim(),
            Email = email,
            IsEmployee = true,
            IsEnabled = true
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        var mechanic = new MechanicEntity
        {
            User = user,
            Phone = request.Phone.TrimToNull(),
            Specialization = request.Specialization.TrimToNull(),
            IsActive = true,
            WorkingHours = request.WorkingHours
                .Select(x => new MechanicWorkingHourEntity
                {
                    DayOfWeek = x.DayOfWeek,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime
                })
                .ToList()
        };

        // The account, the mechanic and the working hours are saved in one transaction
        context.Mechanics.Add(mechanic);
        await context.SaveChangesAsync(ct);

        return mechanic.Id;
    }
}