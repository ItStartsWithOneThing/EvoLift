using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.RepositoryInterfaces;

public interface IExerciseExecutionRepo : IRepository<ExerciseExecution>
{
    Task<ExerciseExecution?> GetExerciseExecutionWithSets(int id, CancellationToken cancellationToken = default);
}
