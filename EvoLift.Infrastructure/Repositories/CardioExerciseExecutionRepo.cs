using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;

namespace EvoLift.Infrastructure.Repositories;

public class CardioExerciseExecutionRepo : Repository<CardioExerciseExecution>, ICardioExerciseExecutionRepo
{
	public CardioExerciseExecutionRepo(EvoLiftDbContext context) : base(context)
    {
    }
}
