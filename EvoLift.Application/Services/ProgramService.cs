using EvoLift.Application.RepositoryInterfaces.Base;

namespace EvoLift.Application.Services;

public class ProgramService
{
    private readonly UserSettingsService _userSettingsService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public ProgramService(IUnitOfWorkFactory unitOfWorkFactory, UserSettingsService userSettingsService)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _userSettingsService = userSettingsService;
    }
}
