namespace EvoLift.Application.RepositoryInterfaces.Base;

public interface IUnitOfWorkFactory
{
    Task<IUnitOfWork> CreateAsync();
}
