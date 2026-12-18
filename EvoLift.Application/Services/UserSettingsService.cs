using AutoMapper;
using EvoLift.Application.DTO;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;
using EvoLift.Domain.Enums;

namespace EvoLift.Application.Services;

public class UserSettingsService
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly IMapper _mapper;

    public UserSettingsService(IUnitOfWorkFactory unitOfWorkFactory, IMapper mapper)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _mapper = mapper;
    }

    public async Task<UserSettingsDto> GetUserSettings(CancellationToken cancellationToken = default)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var existingUserSettings = await uow.UserSettingsRepo.GetUserSettings(cancellationToken);
        if (existingUserSettings != null)
        {
            var (validatedSettings, shouldUpdate) = ValidateSettings(existingUserSettings);
            if (shouldUpdate)
            {
                uow.UserSettingsRepo.Update(validatedSettings);
                await uow.SaveChangesAsync(cancellationToken);
            }
            return _mapper.Map<UserSettingsDto>(validatedSettings);
        }
        else
        {
            var newUserSettings = new UserSettings()
            {
                Language = Languages.English,
                MeasurementSystem = MeasurementSystems.Metric,
                Theme = Themes.Light,
            };

            uow.UserSettingsRepo.Add(newUserSettings);
            await uow.SaveChangesAsync(cancellationToken);
            return _mapper.Map<UserSettingsDto>(newUserSettings);
        }
    }

    private static (UserSettings settings, bool shouldUpdate) ValidateSettings(UserSettings settings)
    {
        var shouldUpdate = false;

        if (!Enum.IsDefined(typeof(Languages), settings.Language)
            || settings.Language == Languages.None)
        {
            shouldUpdate = true;
            settings.Language = Languages.English;
        }
        if (!Enum.IsDefined(typeof(MeasurementSystems), settings.MeasurementSystem)
            || settings.MeasurementSystem == MeasurementSystems.None)
        {
            shouldUpdate = true;
            settings.MeasurementSystem = MeasurementSystems.Metric;
        }
        if (!Enum.IsDefined(typeof(Themes), settings.Theme)
            || settings.Theme == Themes.None)
        {
            shouldUpdate = true;
            settings.Theme = Themes.Light;
        }
        return (settings, shouldUpdate);
    }
}
