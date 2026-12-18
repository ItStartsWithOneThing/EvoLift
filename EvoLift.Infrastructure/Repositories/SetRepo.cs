using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;

namespace EvoLift.Infrastructure.Repositories;

public class SetRepo : Repository<Set>, ISetRepo
{
	public SetRepo(EvoLiftDbContext context) : base(context)
    {
    }
}
