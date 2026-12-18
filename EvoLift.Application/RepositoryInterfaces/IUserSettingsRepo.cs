using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.RepositoryInterfaces;

public interface IUserSettingsRepo : IRepository<UserSettings>
{
    Task<UserSettings?> GetUserSettings(CancellationToken cancellationToken = default);
}
