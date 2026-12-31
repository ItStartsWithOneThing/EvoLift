using EvoLift.Application.RepositoryInterfaces.Base;

namespace EvoLift.Application.Services;

public class ExerciseService
{
    private readonly UserSettingsService _userSettingsService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public ExerciseService(IUnitOfWorkFactory unitOfWorkFactory, UserSettingsService userSettingsService)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _userSettingsService = userSettingsService;
    }
}
