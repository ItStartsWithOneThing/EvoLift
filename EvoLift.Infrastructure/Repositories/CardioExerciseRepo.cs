using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class CardioExerciseRepo : Repository<CardioExercise>, ICardioExerciseRepo
{
    public CardioExerciseRepo(EvoLiftDbContext context) : base(context)
    {
    }
}
