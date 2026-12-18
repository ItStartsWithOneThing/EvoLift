using EvoLift.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EvoLift.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddTransient<AchievementService>();
        services.AddTransient<UserSettingsService>();
        services.AddTransient<WorkoutService>();

        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));

        return services;
    }
}
