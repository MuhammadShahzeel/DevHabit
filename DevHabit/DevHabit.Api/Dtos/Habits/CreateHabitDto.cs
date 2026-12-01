
using DevHabit.Api.Entities;

namespace DevHabit.Api.Dtos.Habits;

public sealed record CreateHabitDto(
    string Name,
    string? Description,
    HabitType Type,
    FrequencyDto Frequency,
    TargetDto Target,
    DateOnly? EndDate,
    MilestoneDto? Milestone);
