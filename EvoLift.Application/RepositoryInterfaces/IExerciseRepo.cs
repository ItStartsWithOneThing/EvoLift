using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.RepositoryInterfaces;

public interface IExerciseRepo : IRepository<Exercise>
{
    Task<Exercise?> GetExerciseWithMusleGroups(int id, CancellationToken cancellationToken = default);
}
