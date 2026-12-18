using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class UserSettingsRepo : Repository<UserSettings>, IUserSettingsRepo
{
    public UserSettingsRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<UserSettings?> GetUserSettings(CancellationToken cancellationToken = default)
    {
        return await Entities.FirstOrDefaultAsync(cancellationToken);
    }
}
