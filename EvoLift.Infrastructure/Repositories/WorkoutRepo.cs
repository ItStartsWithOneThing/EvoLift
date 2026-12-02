using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;

namespace EvoLift.Infrastructure.Repositories;

public class WorkoutRepo : Repository<Workout>, IWorkoutRepo
{
    public WorkoutRepo(EvoLiftDbContext context) : base(context)
    {
    }
}
