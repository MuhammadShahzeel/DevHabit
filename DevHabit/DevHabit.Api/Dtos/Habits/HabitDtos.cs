using DevHabit.Api.Entities;

namespace DevHabit.Api.Dtos.Habits;

public sealed record HabitDto(
    string Id,
    string Name,
    string? Description,
    HabitType Type,
    FrequencyDto Frequency,
    TargetDto Target,
    HabitStatus Status,
    bool IsArchived,
    DateOnly? EndDate,
    MilestoneDto? Milestone,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    DateTime? LastCompletedAtUtc);

public sealed record HabitWithTagsDto(
    string Id,
    string Name,
    string? Description,
    HabitType Type,
    FrequencyDto Frequency,
    TargetDto Target,
    HabitStatus Status,
    bool IsArchived,
    DateOnly? EndDate,
    MilestoneDto? Milestone,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    DateTime? LastCompletedAtUtc,
    string[] Tags);

public sealed record FrequencyDto(
    FrequencyType Type,
    int TimesPerPeriod);

public sealed record TargetDto(
    int Value,
    string Unit);

public sealed record MilestoneDto(
    int Target,
   int Current);

public sealed record HabitsCollectionDto(
    List<HabitDto> Data
);
