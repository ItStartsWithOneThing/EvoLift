using EvoLift.Application.DTO;
using EvoLift.Application.Enums;
using EvoLift.Application.Helpers;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.Services;

public class AchievementService
{
    //TODO: implement adding new achievements when a new set is added or a cardio exercise is completed
    private readonly UserSettingsService _userSettingsService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public AchievementService(IUnitOfWorkFactory unitOfWorkFactory, UserSettingsService userSettingsService)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _userSettingsService = userSettingsService;
    }

    public async Task<AchievementDto> GetMainAchievement()
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var userSettings = await _userSettingsService.GetUserSettings();

        //There could be only one main achievement in the system: cardio or exercise

        var mainExerciseAchievement = await uow.ExerciseAchievementRepo.GetExerciseAchievement(x => x.IsMainAchievement);
        var mainCardioExerciseAchievement = await uow.CardioExerciseAchievementRepo.GetCardioExerciseAchievement(x => x.IsMainAchievement);

        string achievementResult = "";
        if (mainExerciseAchievement?.Set != null)
        {
            achievementResult = GetExerciseAchievementResult(
                mainExerciseAchievement.Set, userSettings.MeasurementSystem);
        }

        if (mainCardioExerciseAchievement?.CardioExerciseExecution != null)
        {
            achievementResult = GetCardioExerciseAchievementResult(
                mainCardioExerciseAchievement, userSettings.MeasurementSystem);
        }

        return new AchievementDto
        {
            Id = mainExerciseAchievement?.Id ?? mainCardioExerciseAchievement?.Id ?? 0,
            WorkoutId = mainExerciseAchievement?.Set?.ExerciseExecution?.WorkoutId ?? mainCardioExerciseAchievement?.CardioExerciseExecution?.WorkoutId ?? 0,
            ExerciseName = mainExerciseAchievement?.Set?.ExerciseExecution?.Exercise?.Name ?? mainCardioExerciseAchievement?.CardioExerciseExecution?.CardioExercise?.Name ?? string.Empty,
            ExecutionType = mainExerciseAchievement == null ? ExecutionType.Cardio : ExecutionType.Exercise,
            IsMainAchievement = true,
            Result = achievementResult
        };
    }

    public async Task<IReadOnlyCollection<AchievementDto>> GetCurrentAchievements()
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var userSettings = await _userSettingsService.GetUserSettings();

        var exerciseAchievements = await uow.ExerciseAchievementRepo.GetExerciseAchievements();
        var cardioAchievements = await uow.CardioExerciseAchievementRepo.GetCardioExerciseAchievements();

        var result = new List<AchievementDto>();

        var exerciseAchievementsResult = exerciseAchievements?.Select(x => new AchievementDto
        {
            Id = x.Id,
            WorkoutId = x.Set!.ExerciseExecution!.WorkoutId,
            ExerciseName = x.Set.ExerciseExecution.Exercise.Name,
            ExecutionType = ExecutionType.Exercise,
            IsMainAchievement = x.IsMainAchievement,
            Result = GetExerciseAchievementResult(x.Set, userSettings.MeasurementSystem)
        }).ToList();

        var cardioAchievementsResult = cardioAchievements?.Select(x => new AchievementDto
        {
            Id = x.Id,
            WorkoutId = x.CardioExerciseExecution.WorkoutId,
            ExerciseName = x.CardioExerciseExecution.CardioExercise!.Name,
            ExecutionType = ExecutionType.Cardio,
            IsMainAchievement = x.IsMainAchievement,
            Result = GetCardioExerciseAchievementResult(x, userSettings.MeasurementSystem)
        }).ToList();

        if (exerciseAchievementsResult != null)
        {
            result.AddRange(exerciseAchievementsResult);
        }
        if (cardioAchievementsResult != null)
        {
            result.AddRange(cardioAchievementsResult);
        }
        return result;
    }

    public async Task<bool> SwitchMainAchievement(
        int newMainAchievementId,
        ExecutionType oldAchievementType,
        ExecutionType newAchievementType)
    {
        var uow = await _unitOfWorkFactory.CreateAsync();

        switch (oldAchievementType)
        {
            case ExecutionType.Exercise:
                var oldExerciseAchievement = (await uow.ExerciseAchievementRepo.FindAsync(
                    x => x.IsMainAchievement))?.FirstOrDefault();
                if (oldExerciseAchievement == null)
                {
                    return false;
                }
                oldExerciseAchievement.IsMainAchievement = false;
                uow.ExerciseAchievementRepo.Update(oldExerciseAchievement);
                break;
            case ExecutionType.Cardio:
                var oldCardioAchievement = (await uow.CardioExerciseAchievementRepo.FindAsync(
                    x => x.IsMainAchievement))?.FirstOrDefault();
                if (oldCardioAchievement == null)
                {
                    return false;
                }
                oldCardioAchievement.IsMainAchievement = false;
                uow.CardioExerciseAchievementRepo.Update(oldCardioAchievement);
                break;
        }

        switch (newAchievementType)
        {
            case ExecutionType.Exercise:
                var newExerciseAchievement = await uow.ExerciseAchievementRepo.GetByIdAsync(newMainAchievementId);
                if (newExerciseAchievement == null)
                {
                    return false;
                }
                newExerciseAchievement.IsMainAchievement = true;
                uow.ExerciseAchievementRepo.Update(newExerciseAchievement);
                break;
            case ExecutionType.Cardio:
                var newCardioAchievement = await uow.CardioExerciseAchievementRepo.GetByIdAsync(newMainAchievementId);
                if (newCardioAchievement == null)
                {
                    return false;
                }
                newCardioAchievement.IsMainAchievement = true;
                uow.CardioExerciseAchievementRepo.Update(newCardioAchievement);
                break;
        }
        return await uow.SaveChangesAsync() > 0;
    }

    public async Task<IReadOnlyCollection<AchievementShortDto>> GetSetsAchievements(IReadOnlyCollection<int> setIds)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var exerciseAchievements = await uow.ExerciseAchievementRepo.FindAsync(
            x => setIds.Contains(x.SetId));

        return exerciseAchievements.Select(x => new AchievementShortDto
        {
            TargetId = x.SetId,
            AchievementId = x.Id,
            ExecutionType = ExecutionType.Exercise
        }).ToList();
    }

    public async Task<IReadOnlyCollection<AchievementShortDto>> GetCardioAchievements(IReadOnlyCollection<int> cardioExecutionIds)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var cardioExerciseAchievements = await uow.CardioExerciseAchievementRepo.FindAsync(
            x => cardioExecutionIds.Contains(x.CardioExerciseExecutionId));

        return cardioExerciseAchievements.Select(x => new AchievementShortDto
        {
            TargetId = x.CardioExerciseExecutionId,
            AchievementId = x.Id,
            ExecutionType = ExecutionType.Cardio
        }).ToList();
    }

    public async Task<IReadOnlyDictionary<int, bool>> IsAchievementPresentInWorkouts(IReadOnlyCollection<int> workoutIds)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var exerciseAchievements = await uow.ExerciseAchievementRepo.GetExerciseAchievements();
        var cardioExerciseAchievements = await uow.CardioExerciseAchievementRepo.GetCardioExerciseAchievements();

        var result = new Dictionary<int, bool>();
        if ((exerciseAchievements == null || exerciseAchievements.Count == 0)
            && (cardioExerciseAchievements == null || cardioExerciseAchievements.Count == 0))
        {
            return result;
        }

        foreach(var workoutId in workoutIds)
        {
            var hasExerciseAchievement = exerciseAchievements?.Any(x => x.Set!.ExerciseExecution!.WorkoutId == workoutId) ?? false;
            var hasCardioAchievement = cardioExerciseAchievements?.Any(x => x.CardioExerciseExecution.WorkoutId == workoutId) ?? false;
            result[workoutId] = hasExerciseAchievement || hasCardioAchievement;
        }
        return result;
    }

    public async Task<ExerciseAchievement?> CreateExerciseAchievementIfRelevant(Set set, IUnitOfWork uow, CancellationToken cancellationToken = default)
    {
        if (set == null || set.ExerciseExecution == null)
        {
            return null;
        }

        var oldAchievement = await uow.ExerciseAchievementRepo.GetExerciseAchievement(x => x.ExerciseId == set.ExerciseExecution.ExerciseId, cancellationToken);
        if (oldAchievement == null)
        {
            var newAchievement = new ExerciseAchievement
            {
                ExerciseId = set.ExerciseExecution.ExerciseId,
                IsMainAchievement = false,
                DateAchieved = DateTime.Now,
                SetId = set.Id,
                Set = set
            };

            uow.ExerciseAchievementRepo.Add(newAchievement);
            return newAchievement;
        }

        if (IsNewSetAchievementBetter(oldAchievement.Set!, set))
        {
            var isMainAchievement = oldAchievement.IsMainAchievement;
            uow.ExerciseAchievementRepo.Remove(oldAchievement);

            var newAchievement = new ExerciseAchievement
            {
                Set = set,
                SetId = set.Id,
                ExerciseId = set.ExerciseExecution.ExerciseId,
                IsMainAchievement = isMainAchievement,
                DateAchieved = DateTime.Now
            };
            uow.ExerciseAchievementRepo.Add(newAchievement);
            return newAchievement;
        }

        return null;
    }

    private static string GetExerciseAchievementResult(Set? set, MeasurementSystems measurementSystem)
    {
        if (set == null)
        {
            return "";
        }

        switch (measurementSystem)
        {
            case MeasurementSystems.Metric:
                return set.WeightKg > 0 ? $"{set.WeightKg}kg x {set.Repetitions}" : $"{set.Repetitions}";
            case MeasurementSystems.Imperial:
                return set.WeightKg > 0 ? $"{MeasurementHelper.KgToLbsString(set.WeightKg)}lbs x {set.Repetitions}" : $"{set.Repetitions}";
            default:
                return "";
        }
    }

    private static string GetCardioExerciseAchievementResult(
        CardioExerciseAchievement? achievement,
        MeasurementSystems measurementSystem)
    {
        if (achievement == null || achievement.CardioExerciseExecution == null)
        {
            return "";
        }

        if (achievement.AchievementType == Domain.Enums.CardioAchievementTypes.LongestDistance)
        {
            switch (measurementSystem)
            {
                case MeasurementSystems.Metric:
                    return $"{MeasurementHelper.MetersToKilometersString(achievement.CardioExerciseExecution.DistanceInMeters)}km";
                case MeasurementSystems.Imperial:
                    return $"{MeasurementHelper.MetersToMilesString(achievement.CardioExerciseExecution.DistanceInMeters)}mi";
                default:
                    return "";
            }
        }

        if (achievement.AchievementType == Domain.Enums.CardioAchievementTypes.LongestSession)
        {
            return $"{FormatHelper.FormatDuration(achievement.CardioExerciseExecution.DurationInSeconds)}";
        }

        // Fallback - Best Tempo as default
        switch (measurementSystem)
        {
            case MeasurementSystems.Metric:
                var pace = MeasurementHelper.CalculatePacePerKm(achievement.CardioExerciseExecution.DistanceInMeters, achievement.CardioExerciseExecution.DurationInSeconds);
                return $"{MeasurementHelper.MetersToKilometersString(achievement.CardioExerciseExecution.DistanceInMeters)}km" +
                    $" in {FormatHelper.FormatDuration(achievement.CardioExerciseExecution.DurationInSeconds)}." +
                    $" Average pace {FormatHelper.FormatDuration(pace.Seconds)}";
            case MeasurementSystems.Imperial:
                var paceImperial = MeasurementHelper.CalculatePacePerMile(achievement.CardioExerciseExecution.DistanceInMeters, achievement.CardioExerciseExecution.DurationInSeconds);
                return $"{MeasurementHelper.MetersToMilesString(achievement.CardioExerciseExecution.DistanceInMeters)}mi" +
                    $" in {FormatHelper.FormatDuration(achievement.CardioExerciseExecution.DurationInSeconds)}." +
                    $" Average pace {FormatHelper.FormatDuration(paceImperial.Seconds)}";
            default:
                return "";
        }
    }

    public static bool IsNewSetAchievementBetter(Set oldAchievementSet, Set newSet)
    {
        var weightDifference = newSet.WeightKg - oldAchievementSet.WeightKg;

        if (Math.Abs(weightDifference) < MeasurementHelper.ToleranceKg)
        {
            return newSet.Repetitions > oldAchievementSet.Repetitions;
        }

        if (oldAchievementSet.Repetitions == newSet.Repetitions)
        {
            return weightDifference >= MeasurementHelper.ToleranceKg;
        }

        var oldEstimatedOneRepMax = MeasurementHelper.CalculateOneTimeMax(oldAchievementSet.WeightKg, oldAchievementSet.Repetitions);
        var newEstimatedOneRepMax = MeasurementHelper.CalculateOneTimeMax(newSet.WeightKg, newSet.Repetitions);

        return newEstimatedOneRepMax - oldEstimatedOneRepMax >= MeasurementHelper.ToleranceKg;
    }

    public static bool IsNewCardioExecutionAchievementBetter(
        CardioExerciseExecution oldCardioExecution,
        CardioExerciseExecution newCardioExecution,
        Domain.Enums.CardioAchievementTypes achievementType)
    {
        switch (achievementType)
        {
            case Domain.Enums.CardioAchievementTypes.BestTempo:
                var oldPace = MeasurementHelper.CalculatePacePerKm(
                    oldCardioExecution.DistanceInMeters,
                    oldCardioExecution.DurationInSeconds);
                var newPace = MeasurementHelper.CalculatePacePerKm(
                    newCardioExecution.DistanceInMeters,
                    newCardioExecution.DurationInSeconds);
                return newPace < oldPace;
            case Domain.Enums.CardioAchievementTypes.LongestDistance:
                return newCardioExecution.DistanceInMeters > oldCardioExecution.DistanceInMeters;
            case Domain.Enums.CardioAchievementTypes.LongestSession:
                return newCardioExecution.DurationInSeconds > oldCardioExecution.DurationInSeconds;
            default:
                return false;
        }
    }
}
