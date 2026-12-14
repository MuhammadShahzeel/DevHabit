using DevHabit.Api.Entities;

namespace DevHabit.Api.Dtos.Habits;

internal static class HabitDtoSelect
{
    public static IQueryable<HabitDto> MapHabitToDto(this IQueryable<Habit> habits)
    {
        return habits.Select(h => new HabitDto(
     h.Id,
     h.Name,
     h.Description,
     h.Type,
     new FrequencyDto(
         h.Frequency.Type,
         h.Frequency.TimesPerPeriod),
     new TargetDto(
         h.Target.Value,
         h.Target.Unit),
     h.Status,
     h.IsArchived,
     h.EndDate,
     h.Milestone == null
         ? null
         : new MilestoneDto(
             h.Milestone.Target,
             h.Milestone.Current),
     h.CreatedAtUtc,
     h.UpdatedAtUtc,
     h.LastCompletedAtUtc));
    }

    public static IQueryable<HabitWithTagsDto> MapHabitWithTagsToDto(this IQueryable<Habit> habits)
    {
        return habits.Select(h => new HabitWithTagsDto(
            h.Id,
            h.Name,
            h.Description,
            h.Type,
            new FrequencyDto(
                h.Frequency.Type,
                h.Frequency.TimesPerPeriod),
            new TargetDto(
                h.Target.Value,
                h.Target.Unit),
            h.Status,
            h.IsArchived,
            h.EndDate,
            h.Milestone == null
                ? null
                : new MilestoneDto(
                    h.Milestone.Target,
                    h.Milestone.Current),
            h.CreatedAtUtc,
            h.UpdatedAtUtc,
            h.LastCompletedAtUtc,
            h.Tags.Select(t => t.Name).ToArray()));
    }

}


public static class HabitMappings
{
    public static Habit ToEntity(this CreateHabitDto dto)
    {
        return new Habit
        {
            Id = $"h_{Guid.CreateVersion7()}",
            Name = dto.Name,
            Description = dto.Description,
            Type = dto.Type,
            Frequency = new Frequency
            {
                Type = dto.Frequency.Type,
                TimesPerPeriod = dto.Frequency.TimesPerPeriod
            },
            Target = new Target
            {
                Value = dto.Target.Value,
                Unit = dto.Target.Unit
            },
            Status = HabitStatus.Ongoing,
            IsArchived = false,
            EndDate = dto.EndDate,
            Milestone = dto.Milestone is null
                ? null
                : new Milestone
                {
                    Target = dto.Milestone.Target,
                    Current = 0
                },
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public static void UpdateFromDto(this Habit habit, UpdateHabitDto dto)
    {
        habit.Name = dto.Name;
        habit.Description = dto.Description;
        habit.Type = dto.Type;
        habit.EndDate = dto.EndDate;

        habit.Frequency = new Frequency
        {
            Type = dto.Frequency.Type,
            TimesPerPeriod = dto.Frequency.TimesPerPeriod
        };

        habit.Target = new Target
        {
            Value = dto.Target.Value,
            Unit = dto.Target.Unit
        };

        if (dto.Milestone is not null)
        {
            habit.Milestone =habit.Milestone?? new Milestone();
            habit.Milestone.Target = dto.Milestone.Target;
        }

        habit.UpdatedAtUtc = DateTime.UtcNow;
    }

    public static HabitDto ToDto(this Habit habit)
    {
        return new HabitDto(
            habit.Id,
            habit.Name,
            habit.Description,
            habit.Type,
            new FrequencyDto(habit.Frequency.Type, habit.Frequency.TimesPerPeriod),
            new TargetDto(habit.Target.Value, habit.Target.Unit),
            habit.Status,
            habit.IsArchived,
            habit.EndDate,
            habit.Milestone is null
                ? null
                : new MilestoneDto(habit.Milestone.Target, habit.Milestone.Current),
            habit.CreatedAtUtc,
            habit.UpdatedAtUtc,
            habit.LastCompletedAtUtc);
    }
}
