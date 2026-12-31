using AutoMapper;
using EvoLift.Application.DTO;
using EvoLift.Application.Enums;
using EvoLift.Application.Helpers;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.Services;

public class WorkoutService
{
    // TODO: Add logic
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

    public async Task<(bool updated, bool hasCurrentAchievement)> UpdateSet(
       int setId,
       int? repetitions,
       double? weight,
       bool? isWarmup,
       CancellationToken cancellationToken = default)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var userSettings = await _userSettingsService.GetUserSettings(cancellationToken);
        var set = await uow.SetRepo.GetSetWithAchievement(setId, cancellationToken);
        if (set == null)
        {
            return (false, false);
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

        var updatedSet = new Set()
        {
            Id = set.Id,
            ExerciseExecutionSequenceNumber = set.ExerciseExecutionSequenceNumber,
            Repetitions = repetitions ?? set.Repetitions,
            WeightKg = weightInKg,
            IsWarmup = isWarmup ?? set.IsWarmup,
            AddedAt = set.AddedAt
        };
        var isUpdatedSetBetter = AchievementService.IsNewSetAchievementBetter(set, updatedSet);

        set.Repetitions = updatedSet.Repetitions;
        set.WeightKg = updatedSet.WeightKg;
        set.IsWarmup = updatedSet.IsWarmup;

        var successfullyUpdated = false;

        if (set.ExerciseAchievement == null)
        {
            if (isUpdatedSetBetter) // New values are better than the old values
            {
                // Not related to the target Set
                var currentExerciseAchievement = await uow.ExerciseAchievementRepo.GetExerciseAchievement(x => x.ExerciseId == set.ExerciseExecution!.ExerciseId, cancellationToken);
                
                if (currentExerciseAchievement == null)
                {
                    var newAchievement = new ExerciseAchievement()
                    {
                        ExerciseId = set.ExerciseExecution!.ExerciseId,
                        DateAchieved = DateTime.Now,
                        Set = set
                    };

                    set.ExerciseAchievement = newAchievement;
                    uow.ExerciseAchievementRepo.Add(newAchievement);
                    uow.SetRepo.Update(set);

                    successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                    return successfullyUpdated ? (true, true) : (false, false);
                }
                else // Compare our Updated Set with the current achievement
                {
                    var isUpdatedBetterThanCurrent = AchievementService.IsNewSetAchievementBetter(currentExerciseAchievement.Set!, updatedSet);
                    if (isUpdatedBetterThanCurrent)
                    {
                        var newAchievement = new ExerciseAchievement()
                        {
                            ExerciseId = set.ExerciseExecution!.ExerciseId,
                            IsMainAchievement = currentExerciseAchievement.IsMainAchievement,
                            DateAchieved = DateTime.Now,
                            Set = set
                        };

                        set.ExerciseAchievement = newAchievement;

                        uow.ExerciseAchievementRepo.Add(newAchievement);
                        uow.ExerciseAchievementRepo.Remove(currentExerciseAchievement);
                        uow.SetRepo.Update(set);

                        successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                        return successfullyUpdated ? (true, true) : (false, false);
                    }
                    else
                    {
                        uow.SetRepo.Update(set);
                        successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                        return successfullyUpdated ? (true, false) : (false, false);
                    }
                }
            }
            else
            {
                uow.SetRepo.Update(set);
                successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                return successfullyUpdated ? (true, false) : (false, false);
            }
        }

        uow.SetRepo.Update(set);

        if (isUpdatedSetBetter) // Set already has achievement and new values are better than the old values
        {
            successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
            return successfullyUpdated ? (true, true) : (false, true);
        }
        else
        {
            var allSetsForExercise = (await uow.SetRepo.GetSetsWithAchievements(x => x.ExerciseExecution!.ExerciseId == set.ExerciseExecution!.ExerciseId, cancellationToken)).ToList();

            var bestSet = TakeBestSet(allSetsForExercise);
            if (bestSet == null)
            {
                //TODO: Log inapropriate behaviour - no sets were found

                successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                return successfullyUpdated ? (true, true) : (false, true);
            }

            if (bestSet.Id == set.Id) // Updated Set is the best one
            {
                successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                return successfullyUpdated ? (true, true) : (false, true);
            }
            else // Updated Set is not the best one
            {
                var newAchievement = new ExerciseAchievement()
                {
                    ExerciseId = bestSet.ExerciseExecution!.ExerciseId,
                    IsMainAchievement = set.ExerciseAchievement.IsMainAchievement,
                    DateAchieved = DateTime.Now,
                    Set = bestSet
                };
                uow.ExerciseAchievementRepo.Remove(set.ExerciseAchievement);
                set.ExerciseAchievement = null;

                uow.ExerciseAchievementRepo.Add(newAchievement);

                successfullyUpdated = await uow.SaveChangesAsync(cancellationToken) > 0;
                return successfullyUpdated ? (true, false) : (false, false);
                //TODO: Consider to check whether a new best achievement is present in a current workout and add logo
            }
        }
    }

    public async Task<bool> UpdateCardioExecution(CardioExerciseExecutionUpdateDto execution, CancellationToken cancellationToken)
    {
        await using var uow = await _unitOfWorkFactory.CreateAsync();
        var cardioExecutionOld = await uow.CardioExerciseExecutionRepo.GetCardioExerciseExecutionWithAchievements(execution.Id, cancellationToken);
        if (cardioExecutionOld == null)
        {
            return false; //TODO: consider throw exception and log it
        }

        var userSettings = await _userSettingsService.GetUserSettings(cancellationToken);

        var updatedCardioExerciseExecution = new CardioExerciseExecution()
        {
            Incline = execution.Incline ?? cardioExecutionOld.Incline,
            AverageHeartRate = execution.AverageHeartRate ?? cardioExecutionOld.AverageHeartRate,
            StartedAt = execution.StartedAt ?? cardioExecutionOld.StartedAt,
            EndedAt = execution.EndedAt ?? cardioExecutionOld.EndedAt
        };
        updatedCardioExerciseExecution.DurationInSeconds = (int)((updatedCardioExerciseExecution.EndedAt - updatedCardioExerciseExecution.StartedAt)?.TotalSeconds ?? 0);
        switch (userSettings.MeasurementSystem)
        {
            case MeasurementSystems.Metric:
                updatedCardioExerciseExecution.DistanceInMeters = execution.Distance ?? cardioExecutionOld.DistanceInMeters;
                break;
            case MeasurementSystems.Imperial:
                if (execution.Distance.HasValue)
                {
                    updatedCardioExerciseExecution.DistanceInMeters = MeasurementHelper.YardsToMeters(execution.Distance.Value);
                }
                else
                {
                    updatedCardioExerciseExecution.DistanceInMeters = cardioExecutionOld.DistanceInMeters;
                }
                break;
        }

        var allCardioExecutionsForExercise = (await uow.CardioExerciseExecutionRepo.GetCardioExerciseExecutionsWithAchievements(
            x => x.CardioExerciseId == cardioExecutionOld.CardioExerciseId && x.Id != cardioExecutionOld.Id, cancellationToken)).ToList();

        #region BestTempoContext
        var newTempoBetterThanOld = 
            MeasurementHelper.CalculatePacePerKm(
                updatedCardioExerciseExecution.DistanceInMeters,
                updatedCardioExerciseExecution.DurationInSeconds)
            < 
            MeasurementHelper.CalculatePacePerKm(
                cardioExecutionOld.DistanceInMeters,
                cardioExecutionOld.DurationInSeconds);

        var cardioExecutionOldAchievement = cardioExecutionOld.CardioExerciseAchievements.FirstOrDefault(x => x.AchievementType == Domain.Enums.CardioAchievementTypes.BestTempo);
        if (cardioExecutionOldAchievement != null) // Target execution has BestTempo achievement
        {
            if (!newTempoBetterThanOld)
            {
                var bestTempoExecution = TakeBestCardioExecution(allCardioExecutionsForExercise, Domain.Enums.CardioAchievementTypes.BestTempo);
                // If bestTempoExecution is null, then no changes to achievements
                // Otherwise, compare best with current and update accordingly
                // Updated execution is the best one, then do nothing, otherwise update the achievement to the best one
                if (bestTempoExecution != null) 
                {
                    var isUpdatedExecutionHasBestTempo = 
                            MeasurementHelper.CalculatePacePerKm(
                                updatedCardioExerciseExecution.DistanceInMeters,
                                updatedCardioExerciseExecution.DurationInSeconds)
                            < 
                            MeasurementHelper.CalculatePacePerKm(
                                bestTempoExecution.DistanceInMeters,
                                bestTempoExecution.DurationInSeconds);

                    if (!isUpdatedExecutionHasBestTempo)
                    {
                        var newBestTempoAchievement = new CardioExerciseAchievement()
                        {
                            CardioExerciseId = bestTempoExecution.CardioExerciseId,
                            IsMainAchievement = cardioExecutionOldAchievement.IsMainAchievement,
                            AchievementType = Domain.Enums.CardioAchievementTypes.BestTempo,
                            DateAchieved = DateTime.Now,
                            CardioExerciseExecutionId = bestTempoExecution.Id
                        };
                        uow.CardioExerciseAchievementRepo.Add(newBestTempoAchievement);
                        uow.CardioExerciseAchievementRepo.Remove(cardioExecutionOldAchievement);
                        cardioExecutionOld.CardioExerciseAchievements.Remove(cardioExecutionOldAchievement);
                    }
                }
            }
        }
        else
        {
            var currentBestTempoAchievement = await uow.CardioExerciseAchievementRepo.GetCardioExerciseAchievement(
                x => x.CardioExerciseId == cardioExecutionOld.CardioExerciseId
                    && x.AchievementType == Domain.Enums.CardioAchievementTypes.BestTempo,
                cancellationToken);
            if (newTempoBetterThanOld)
            {
                currentBestTempoAchievement.CardioExerciseExecutionId = cardioExecutionOld.Id;
                uow.CardioExerciseAchievementRepo.Update(currentBestTempoAchievement);
            }
        }
        #endregion

        // LongestSession context

        // LongestDistance context

        // Take current execution achievements
        // Go through all achievements and check whether which we have
        // Retreive all similar type achievements for this exercise
        // Go through execution achievements and compare new and old values (When we have achievement)
        //      If new better - update only value for execution
        //      If old better - remove existing one and compare with all similar type achievements for this exercise and add new achievement if relevant
        // Execution doesn't have any achievemnts
        //      If new better - compare with all similar type achievements for this exercise and add new achievement and remove old if relevant
        //      If old better - update only value for execution

        cardioExecutionOld.DistanceInMeters = execution.DistanceInMeters ?? cardioExecutionOld.DistanceInMeters;
        cardioExecutionOld.Incline = execution.Incline ?? cardioExecutionOld.Incline;
        cardioExecutionOld.AverageHeartRate = execution.AverageHeartRate ?? cardioExecutionOld.AverageHeartRate;
        cardioExecutionOld.StartedAt = execution.StartedAt ?? cardioExecutionOld.StartedAt;
        cardioExecutionOld.EndedAt = execution.EndedAt ?? cardioExecutionOld.EndedAt;

        uow.CardioExerciseExecutionRepo.Update(cardioExecutionOld);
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
            ExerciseExecutionSequenceNumber = exerciseExecution.Sets.Select(x => x.ExerciseExecutionSequenceNumber).DefaultIfEmpty(0).Max() + 1,
            Repetitions = repetitions,
            WeightKg = weightInKg,
            IsWarmup = isWarmup,
            AddedAt = DateTime.Now,
            ExerciseExecution = exerciseExecution,
            ExerciseExecutionId = exerciseExecution.Id
        };

        var achievement = await _achievementService.CreateExerciseAchievementIfRelevant(newSet, uow, cancellationToken);
        if (achievement != null)
        {
            newSet.ExerciseAchievement = achievement;
        }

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
                    .Max(new[]
                    {
                        workout.ExerciseExecutions.Select(x => x.WorkoutSequenceNumber).DefaultIfEmpty(0).Max(),
                        workout.CardioExecutions.Select(x => x.WorkoutSequenceNumber).DefaultIfEmpty(0).Max()
                    }) + 1,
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
                    .Max(new[]
                    {
                        workout.ExerciseExecutions.Select(x => x.WorkoutSequenceNumber).DefaultIfEmpty(0).Max(),
                        workout.CardioExecutions.Select(x => x.WorkoutSequenceNumber).DefaultIfEmpty(0).Max()
                    }) + 1,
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

    // TODO : If delete current achievement, check all SETS in order to get the best SET and add new achievement/Update existing.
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
                    ExerciseName = cardioExecution.CardioExercise!.Name,
                    Image = cardioExecution.CardioExercise.Image,
                    IsPredefined = cardioExecution.CardioExercise.IsPredefined,
                    TargetMuscleGroup = MuscleGroups.Cardio,
                    TargetMainMuscleGroup = MainMuscleGroups.Cardio,
                    DisplayColor = (DisplayColors)cardioExecution.CardioExercise.DisplayColor,
                    Distance = currentMeasurementSystem == MeasurementSystems.Metric 
                        ? cardioExecution.DistanceInMeters 
                        : MeasurementHelper.MetersToYards(cardioExecution.DistanceInMeters),
                    DurationInSeconds = cardioExecution.DurationInSeconds,
                    AveragePace = currentMeasurementSystem == MeasurementSystems.Metric 
                        ? MeasurementHelper.CalculatePacePerKm(cardioExecution.DistanceInMeters, cardioExecution.DurationInSeconds)
                        : MeasurementHelper.CalculatePacePerMile(cardioExecution.DistanceInMeters, cardioExecution.DurationInSeconds),
                    Incline = cardioExecution.Incline,
                    AverageHeartRate = cardioExecution.AverageHeartRate,
                    StartedAt = cardioExecution.StartedAt,
                    EndedAt = cardioExecution.EndedAt,
                    HasCardioAchievement = cardioExecution.CardioExerciseAchievements != null && cardioExecution.CardioExerciseAchievements.Any()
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
            description += $" {MeasurementHelper.MetersToKilometersString(execution.Distance)}km in {FormatHelper.FormatDuration(execution.DurationInSeconds)}";
        }
        else if (measurementSystem == MeasurementSystems.Imperial)
        {
            description += $" {MeasurementHelper.YardsToMilesString(execution.Distance)}mi in {FormatHelper.FormatDuration(execution.DurationInSeconds)}";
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

    private static Set? TakeBestSet(IReadOnlyList<Set> sets)
    {
        if (sets == null || sets.Count == 0)
        {
            return null;
        }

        var bestSetIndex = 0;
        var bestSet = sets[bestSetIndex];
        for (int i = 1; i < sets.Count; i++)
        {
            var currentSet = sets[i];
            if (AchievementService.IsNewSetAchievementBetter(bestSet, currentSet))
            {
                bestSetIndex = i;
                bestSet = currentSet;
            }
        }
        return sets[bestSetIndex];
    }

    private static CardioExerciseExecution? TakeBestCardioExecution(
        IReadOnlyList<CardioExerciseExecution> executions,
        Domain.Enums.CardioAchievementTypes achievementType)
    {
        if (executions == null || executions.Count == 0)
        {
            return null;
        }
        var bestExecutionIndex = 0;
        var bestExecution = executions[bestExecutionIndex];
        for (int i = 1; i < executions.Count; i++)
        {
            var currentExecution = executions[i];
            if (AchievementService.IsNewCardioExecutionAchievementBetter(bestExecution, currentExecution, achievementType))
            {
                bestExecutionIndex = i;
                bestExecution = currentExecution;
            }
        }
        return executions[bestExecutionIndex];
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
