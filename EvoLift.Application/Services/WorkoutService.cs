using AutoMapper;
using EvoLift.Application.DTO;
using EvoLift.Application.Enums;
using EvoLift.Application.Helpers;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.Services;

public class WorkoutService
{
    private readonly UserSettingsService _userSettingsService;
    private readonly AchievementService _achievementService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly IMapper _mapper;

    public WorkoutService(
        UserSettingsService userSettingsService,
        AchievementService achievementService,
        IUnitOfWorkFactory unitOfWorkFactory,
        IMapper mapper)
    {
        _userSettingsService = userSettingsService;
        _achievementService = achievementService;
        _unitOfWorkFactory = unitOfWorkFactory;
        _mapper = mapper;
    }

    public async Task<WorkoutDto> GetWorkout(int id)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var workout = await uow.WorkoutRepo.GetWorkoutById(id)
            ?? throw new Exception($"Workout with id {id} not found"); // Create an exception class for this

        var userSettings = await _userSettingsService.GetUserSettings();
        var executions = await GetOrderedExecutions(workout.CardioExecutions, workout.ExerciseExecutions, userSettings.MeasurementSystem);

        return new WorkoutDto()
        {
            Id = workout.Id,
            Name = workout.Name,
            StartedAt = workout.StartedAt,
            EndedAt = workout.EndedAt,
            DurationInSeconds = workout.DurationInSeconds,
            Notes = workout.Notes,
            MuscleGroups = executions.Select(e => e.TargetMuscleGroup).Distinct().ToList(),
            Executions = executions
        };
    }

    public async Task<WorkoutDto?> CreateAndGetNewWorkout()
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var workout = new Workout()
        {
            StartedAt = DateTime.Now
        };

        uow.WorkoutRepo.Add(workout);
        return await uow.SaveChangesAsync() > 0 ? _mapper.Map<WorkoutDto>(workout) : null;
    }

    public async Task<IReadOnlyCollection<WorkoutInfoDto>> GetWorkoutsInDateRange(DateTime fromDate, DateTime toDate)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();

        var userSettings = await _userSettingsService.GetUserSettings();

        var workouts = await uow.WorkoutRepo.GetWorkoutsWithExecutions(w => w.StartedAt >= fromDate && w.StartedAt <= toDate);
        if (workouts == null || workouts.Count == 0)
        {
            return Array.Empty<WorkoutInfoDto>();
        }

        var workoutsAchievements = await _achievementService.IsAchievementPresentInWorkouts(workouts.Select(w => w.Id).ToList());

        var result = new List<WorkoutInfoDto>();
        foreach (var workout in workouts)
        {
            var executions = await GetOrderedExecutions(workout.CardioExecutions, workout.ExerciseExecutions, userSettings.MeasurementSystem);
            var mainMuscleGroups = executions.Select(e => e.TargetMainMuscleGroup).ToList();

            var workoutDto = new WorkoutInfoDto()
            {
                Id = workout.Id,
                MainMuscleGroups = mainMuscleGroups,
                Name = workout.Name ?? GetWorkoutNameFromMainMuscleGroups(mainMuscleGroups),
                StartDate = workout.StartedAt,
                Duration = FormatHelper.FormatDuration(workout.DurationInSeconds),
                Notes = workout.Notes,
                Exercises = GetExecutionsShortDescription(executions, userSettings.MeasurementSystem),
                HasAchievement = workoutsAchievements.ContainsKey(workout.Id) && workoutsAchievements[workout.Id]
            };

            result.Add(workoutDto);
        }

        return result;
    }

    public async Task<bool> UpdateWorkoutDates(DateTime? StartDate, DateTime? EndDate, int workoutId, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetByIdAsync(workoutId, cancellationToken);
        if (workout == null)
        {
            return false;
        }
        if (StartDate.HasValue)
        {
            workout.StartedAt = StartDate.Value;
        }
        if (EndDate.HasValue)
        {
            workout.EndedAt = EndDate.Value;
            workout.DurationInSeconds = (int)(workout.EndedAt.Value - workout.StartedAt).TotalSeconds;
        }
        uow.WorkoutRepo.Update(workout);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateWorkoutName(string name, int workoutId, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetByIdAsync(workoutId, cancellationToken);
        if (workout == null)
        {
            return false;
        }
        workout.Name = name;
        uow.WorkoutRepo.Update(workout);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateWorkoutNotes(string notes, int workoutId, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetByIdAsync(workoutId, cancellationToken);
        if (workout == null)
        {
            return false;
        }
        workout.Notes = notes;
        uow.WorkoutRepo.Update(workout);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> AddSet(
        int workoutId,
        int exerciseExecutionId,
        int repetitions,
        double weight,
        bool isWarmup = false,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var userSettings = await _userSettingsService.GetUserSettings(cancellationToken);
        var exerciseExecution = await uow.ExerciseExecutionRepo.GetExerciseExecutionWithSets(exerciseExecutionId, cancellationToken);
        if (exerciseExecution == null || exerciseExecution.WorkoutId != workoutId)
        {
            return false;
        }

        if (exerciseExecution.Sets == null)
        {
            exerciseExecution.Sets = new List<Set>();
        }

        var weightInKg = userSettings.MeasurementSystem == MeasurementSystems.Metric ? weight : MeasurementHelper.LbsToKg(weight);

        var newSet = new Set()
        {
            ExerciseExecutionSequenceNumber = exerciseExecution.Sets.Max(x => x.ExerciseExecutionSequenceNumber) + 1,
            Repetitions = repetitions,
            WeightKg = weightInKg,
            IsWarmup = isWarmup,
            AddedAt = DateTime.Now,
            ExerciseExecution = exerciseExecution,
            ExerciseExecutionId = exerciseExecution.Id
        };
        exerciseExecution.Sets.Add(newSet);
        uow.ExerciseExecutionRepo.Update(exerciseExecution);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<WorkoutExerciseCardioExecutionDto?> AddExerciseExecution(int workoutId, int exerciseId, ExecutionType executionType, CancellationToken cancellationToken = default)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetWorkoutById(workoutId, cancellationToken);
        if (workout == null)
        {
            return null;
        }
        if (workout.ExerciseExecutions == null)
        {
            workout.ExerciseExecutions = new List<ExerciseExecution>();
        }

        if (executionType == ExecutionType.Exercise)
        {
            var exercise = await uow.ExerciseRepo.GetExerciseWithMusleGroups(exerciseId, cancellationToken);
            if (exercise == null || exercise.ExerciseMuscleGroups?.Any() != true)
            {
                return null;
            }

            var newExerciseExecution = new ExerciseExecution()
            {
                WorkoutSequenceNumber = Enumerable
                    .Max([
                        workout.ExerciseExecutions.Max(x => x.WorkoutSequenceNumber),
                        workout.CardioExecutions.Max(x => x.WorkoutSequenceNumber)
                        ]) + 1,
                ExerciseId = exerciseId,
                WorkoutId = workoutId,
                AddedAt = DateTime.Now
            };
            workout.ExerciseExecutions.Add(newExerciseExecution);
            uow.WorkoutRepo.Update(workout);

            var updateWasSuccessfull = await uow.SaveChangesAsync(cancellationToken) > 0;
            if (updateWasSuccessfull)
            {
                var displayColor = exercise.ExerciseMuscleGroups.FirstOrDefault(x => x.IsTargetMuscleGroupForExercise)?.MuscleGroup?.DisplayColor;

                return new WorkoutExerciseCardioExecutionDto()
                {
                    ExecutionId = newExerciseExecution.Id,
                    ExecutionType = ExecutionType.Exercise,
                    WorkoutSequenceNumber = newExerciseExecution.WorkoutSequenceNumber,
                    ExerciseName = exercise.Name,
                    Image = exercise.Image,
                    IsPredefined = exercise.IsPredefined,
                    TargetMuscleGroup = GetExecutionTargetMuscleGroup(newExerciseExecution),
                    TargetMainMuscleGroup = GetExecutionTargetMainMuscleGroup(newExerciseExecution),
                    DisplayColor = displayColor == null ? DisplayColors.Green : (DisplayColors)displayColor,
                    AddedAt = newExerciseExecution.AddedAt
                };
            }
            return null;
        }

        if (executionType == ExecutionType.Cardio)
        {
            var cardioExercise = await uow.CardioExerciseRepo.GetByIdAsync(exerciseId, cancellationToken);
            if (cardioExercise == null)
            {
                return null;
            }
            var newCardioExecution = new CardioExerciseExecution()
            {
                WorkoutSequenceNumber = Enumerable
                    .Max([
                        workout.ExerciseExecutions.Max(x => x.WorkoutSequenceNumber),
                        workout.CardioExecutions.Max(x => x.WorkoutSequenceNumber)
                        ]) + 1,
                CardioExerciseId = exerciseId,
                WorkoutId = workoutId,
                AddedAt = DateTime.Now
            };
            workout.CardioExecutions.Add(newCardioExecution);
            uow.WorkoutRepo.Update(workout);
            var updateWasSuccessfull = await uow.SaveChangesAsync(cancellationToken) > 0;
            if (updateWasSuccessfull)
            {
                return new WorkoutExerciseCardioExecutionDto()
                {
                    ExecutionId = newCardioExecution.Id,
                    ExecutionType = ExecutionType.Cardio,
                    WorkoutSequenceNumber = newCardioExecution.WorkoutSequenceNumber,
                    ExerciseName = cardioExercise.Name,
                    Image = cardioExercise.Image,
                    IsPredefined = cardioExercise.IsPredefined,
                    TargetMuscleGroup = MuscleGroups.Cardio,
                    TargetMainMuscleGroup = MainMuscleGroups.Cardio,
                    DisplayColor = (DisplayColors)cardioExercise.DisplayColor
                };
            }
        }
        
        return null;
    }

    public async Task<bool> UpdateSet(
        int setId,
        int? repetitions,
        double? weight,
        bool? isWarmup,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var userSettings = await _userSettingsService.GetUserSettings(cancellationToken);
        var set = await uow.SetRepo.GetByIdAsync(setId, cancellationToken);
        if (set == null)
        {
            return false;
        }

        double weightInKg;
        if (weight != null)
        {
            weightInKg = userSettings.MeasurementSystem == MeasurementSystems.Metric ? weight.Value : MeasurementHelper.LbsToKg(weight.Value);
        }
        else
        {
            weightInKg = set.WeightKg;
        }

        set.Repetitions = repetitions ?? set.Repetitions;
        set.WeightKg = weightInKg;
        set.IsWarmup = isWarmup ?? set.IsWarmup;

        uow.SetRepo.Update(set);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateCardioExecution(CardioExerciseExecutionUpdateDto execution, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var cardioExecutionEntity = await uow.CardioExerciseExecutionRepo.GetByIdAsync(execution.Id, cancellationToken);
        if (cardioExecutionEntity == null)
        {
            return false;
        }

        cardioExecutionEntity.DistanceInMeters = execution.DistanceInMeters ?? cardioExecutionEntity.DistanceInMeters;
        cardioExecutionEntity.AveragePace = execution.AveragePace ?? cardioExecutionEntity.AveragePace;
        cardioExecutionEntity.Incline = execution.Incline ?? cardioExecutionEntity.Incline;
        cardioExecutionEntity.AverageHeartRate = execution.AverageHeartRate ?? cardioExecutionEntity.AverageHeartRate;
        cardioExecutionEntity.StartedAt = execution.StartedAt ?? cardioExecutionEntity.StartedAt;
        cardioExecutionEntity.EndedAt = execution.EndedAt ?? cardioExecutionEntity.EndedAt;

        uow.CardioExerciseExecutionRepo.Update(cardioExecutionEntity);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteSet(int workoutId, int exerciseExecutionId, int setId, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var exerciseExecution = await uow.ExerciseExecutionRepo.GetExerciseExecutionWithSets(exerciseExecutionId, cancellationToken);
        if (exerciseExecution == null || exerciseExecution.WorkoutId != workoutId)
        {
            return false;
        }

        var setToRemove = exerciseExecution.Sets?.FirstOrDefault(s => s.Id == setId);
        if (setToRemove == null || exerciseExecution.Sets == null)
        {
            return true;
        }

        exerciseExecution.Sets.Remove(setToRemove);
        uow.ExerciseExecutionRepo.Update(exerciseExecution);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteExecution(int workoutId, int executionId, ExecutionType executionType, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetWorkoutById(workoutId, cancellationToken);
        if (workout == null)
        {
            return false;
        }

        switch (executionType)
        {
            case ExecutionType.Cardio:
                var cardioExecution = workout.CardioExecutions?.FirstOrDefault(e => e.Id == executionId);
                if (cardioExecution == null || workout.CardioExecutions == null)
                {
                    return true;
                }
                workout.CardioExecutions.Remove(cardioExecution);
                break;
            case ExecutionType.Exercise:
                var exerciseExecution = workout.ExerciseExecutions?.FirstOrDefault(e => e.Id == executionId);
                if (exerciseExecution == null || workout.ExerciseExecutions == null)
                {
                    return true;
                }
                workout.ExerciseExecutions.Remove(exerciseExecution);
                break;
            default:
                return false;
        }

        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteWorkout(int workoutId, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var workout = await uow.WorkoutRepo.GetByIdAsync(workoutId, cancellationToken);
        if (workout == null)
        {
            return false;
        }

        uow.WorkoutRepo.Remove(workout);
        return await uow.SaveChangesAsync(cancellationToken) > 0;
    }

    private async Task<List<WorkoutExerciseCardioExecutionDto>> GetOrderedExecutions(
        ICollection<CardioExerciseExecution> cardioExecutions,
        ICollection<ExerciseExecution> exerciseExecutions,
        MeasurementSystems currentMeasurementSystem)
    {
        var result = new List<WorkoutExerciseCardioExecutionDto>();

        if (cardioExecutions?.Any() == true)
        {
            foreach(var cardioExecution in cardioExecutions)
            {
                var dto = new WorkoutExerciseCardioExecutionDto()
                {
                    ExecutionId = cardioExecution.Id,
                    ExecutionType = ExecutionType.Cardio,
                    WorkoutSequenceNumber = cardioExecution.WorkoutSequenceNumber,
                    ExerciseName = cardioExecution.CardioExercise.Name,
                    Image = cardioExecution.CardioExercise.Image,
                    IsPredefined = cardioExecution.CardioExercise.IsPredefined,
                    TargetMuscleGroup = MuscleGroups.Cardio,
                    TargetMainMuscleGroup = MainMuscleGroups.Cardio,
                    DisplayColor = (DisplayColors)cardioExecution.CardioExercise.DisplayColor,
                    Distance = currentMeasurementSystem == MeasurementSystems.Metric 
                        ? cardioExecution.DistanceInMeters 
                        : MeasurementHelper.MetersToFootsDouble(cardioExecution.DistanceInMeters),
                    DurationInSeconds = cardioExecution.DurationInSeconds,
                    AveragePace = cardioExecution.AveragePace,
                    Incline = cardioExecution.Incline,
                    AverageHeartRate = cardioExecution.AverageHeartRate,
                    StartedAt = cardioExecution.StartedAt,
                    EndedAt = cardioExecution.EndedAt,
                    HasCardioAchievement = cardioExecution.CardioExerciseAchievement != null && cardioExecution.CardioExerciseAchievement.IsCurrentForExercise
                };
                result.Add(dto);
            }
        }

        if (exerciseExecutions?.Any() == true)
        {
            foreach (var exerciseExecution in exerciseExecutions)
            {
                var displayColor = exerciseExecution.Exercise.ExerciseMuscleGroups
                    .FirstOrDefault(x => x.IsTargetMuscleGroupForExercise)?.MuscleGroup?.DisplayColor;

                var dto = new WorkoutExerciseCardioExecutionDto()
                {
                    ExecutionId = exerciseExecution.Id,
                    ExecutionType = ExecutionType.Exercise,
                    WorkoutSequenceNumber = exerciseExecution.WorkoutSequenceNumber,
                    ExerciseName = exerciseExecution.Exercise.Name,
                    Image = exerciseExecution.Exercise.Image,
                    IsPredefined = exerciseExecution.Exercise.IsPredefined,
                    TargetMuscleGroup = GetExecutionTargetMuscleGroup(exerciseExecution),
                    TargetMainMuscleGroup = GetExecutionTargetMainMuscleGroup(exerciseExecution),
                    DisplayColor = displayColor == null ? DisplayColors.Green : (DisplayColors)displayColor,
                    AddedAt = exerciseExecution.AddedAt,
                    OverallWeightInTons = exerciseExecution.OverallWeightInTons,
                    Sets = await MapSets(exerciseExecution.Sets, currentMeasurementSystem)
                };
                result.Add(dto);
            }
        }

        return result.OrderBy(e => e.WorkoutSequenceNumber).ToList();
    }

    private static MuscleGroups GetExecutionTargetMuscleGroup(ExerciseExecution exerciseExecution)
    {
        var muscleGroup = exerciseExecution.Exercise.ExerciseMuscleGroups
                                    .FirstOrDefault(x => x.IsTargetMuscleGroupForExercise)?.MuscleGroup;
        if (muscleGroup == null)
        {
            return MuscleGroups.Cardio;
        }
        return (MuscleGroups)muscleGroup.MuscleGroupName;
    }

    private static MainMuscleGroups GetExecutionTargetMainMuscleGroup(ExerciseExecution exerciseExecution)
    {
        var muscleGroup = exerciseExecution.Exercise.ExerciseMuscleGroups
                                    .FirstOrDefault(x => x.IsTargetMuscleGroupForExercise)?.MuscleGroup;
        if (muscleGroup == null)
        {
            return MainMuscleGroups.Cardio;
        }
        return (MainMuscleGroups)muscleGroup.MainMuscleGroupName;
    }

    private static string GetWorkoutNameFromMainMuscleGroups(List<MainMuscleGroups> mainMuscleGroups)
    {
        if (mainMuscleGroups == null || mainMuscleGroups.Count == 0)
        {
            return "";
        }

        return string.Join(", ", mainMuscleGroups.Select(mg => mg.ToString()));
    }

    private static string[] GetExecutionsShortDescription(
        List<WorkoutExerciseCardioExecutionDto> executions,
        MeasurementSystems measurementSystem)
    {
        if (executions == null || executions.Count == 0)
        {
            return Array.Empty<string>();
        }

        var executionsDescription = new List<string>();

        for (int i = 0; i < executions.Count && i < 2; i++)
        {
            if (executions[i].ExecutionType == ExecutionType.Cardio)
            {
                executionsDescription[i] = GetCardioExecutionShortDescription(executions[i], measurementSystem);
            }
            else
            {
                executionsDescription[i] = GetExerciseExecutionShortDescription(executions[i]);
            }
        }
        return executionsDescription.ToArray();
    }

    private static string GetCardioExecutionShortDescription(
        WorkoutExerciseCardioExecutionDto execution,
        MeasurementSystems measurementSystem)
    {
        var description = execution.ExerciseName;

        if (measurementSystem == MeasurementSystems.Metric)
        {
            description += $" {MeasurementHelper.MetersToKilometersString(execution.Distance)} km in {FormatHelper.FormatDuration(execution.DurationInSeconds)}";
        }
        else if (measurementSystem == MeasurementSystems.Imperial)
        {
            description += $" {MeasurementHelper.FootsToMilesString(execution.Distance)} mi in {FormatHelper.FormatDuration(execution.DurationInSeconds)}";
        }
        return description;
    }

    private static string GetExerciseExecutionShortDescription(
        WorkoutExerciseCardioExecutionDto execution)
    {
        return execution.ExerciseName + 
            (execution.Sets?.Count > 0 
            ? execution.Sets.Count.ToString() + " sets"
            : "");
    }

    private async Task<List<SetDto>> MapSets(ICollection<Set>? sets, MeasurementSystems currentMeasurementSystem)
    {
        if (sets == null || sets.Count == 0)
        {
            return new List<SetDto>();
        }

        var achievements = await _achievementService.GetSetsAchievements(sets.Select(s => s.Id).ToList());

        var result = new List<SetDto>();
        foreach (var set in sets)
        {
            var dto = new SetDto()
            {
                Id = set.Id,
                ExerciseExecutionSequenceNumber = set.ExerciseExecutionSequenceNumber,
                Repetitions = set.Repetitions,
                Weight = currentMeasurementSystem == MeasurementSystems.Metric ? set.WeightKg : MeasurementHelper.KgToLbs(set.WeightKg),
                IsWarmup = set.IsWarmup,
                AddedAt = set.AddedAt,
                HasAchievement = achievements?.Any(a => a.TargetId == set.Id) ?? false
            };
            result.Add(dto);
        }
        return result;
    }




    // TODO: REMOVE. THIS METHOD SERVES AS AN EXAMPLE OF HOW TO GET MAIN MUSCLE GROUPS FROM EXECUTIONS. IT'S NOT USED IN THE CURRENT IMPLEMENTATION.
    private static List<MainMuscleGroups> GetMainMuscleGroups(ICollection<MuscleGroups> muscleGroups)
    {
        if (muscleGroups == null || muscleGroups.Count == 0)
        {
            return new List<MainMuscleGroups>();
        }

        var result = new List<MainMuscleGroups>();
        foreach (var muscleGroup in muscleGroups)
        {
            switch (muscleGroup)
            {
                case MuscleGroups.Calfs:
                case MuscleGroups.Quads:
                case MuscleGroups.Hamstrings:
                    result.Add(MainMuscleGroups.Legs);
                    break;
                case MuscleGroups.Abs:
                    result.Add(MainMuscleGroups.Abs);
                    break;
                case MuscleGroups.Lats:
                case MuscleGroups.Traps:
                    result.Add(MainMuscleGroups.Back);
                    break;
                case MuscleGroups.Chest:
                    result.Add(MainMuscleGroups.Chest);
                    break;
                case MuscleGroups.Biceps:
                case MuscleGroups.Triceps:
                case MuscleGroups.Forearms:
                    result.Add(MainMuscleGroups.Arms);
                    break;
                case MuscleGroups.FrontDelts:
                case MuscleGroups.MidDelts:
                case MuscleGroups.BackDelts:
                    result.Add(MainMuscleGroups.Shoulders);
                    break;
                default:
                    result.Add(MainMuscleGroups.Cardio);
                    break;
            }
        }

        return result.Distinct().ToList();
    }
}
