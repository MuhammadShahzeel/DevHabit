using DevHabit.Api.Entities;

namespace DevHabit.Api.Dtos.Habits;

public sealed record UpdateHabitDto(
    string Name,
    string? Description,
    HabitType Type,
    FrequencyDto Frequency,
    TargetDto Target,
    DateOnly? EndDate,
    UpdateMilestoneDto? Milestone);

public sealed record UpdateMilestoneDto(int Target);
