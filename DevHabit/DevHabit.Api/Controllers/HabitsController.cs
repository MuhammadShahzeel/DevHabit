using DevHabit.Api.Database;
using DevHabit.Api.Entities;
using DevHabit.Api.Dtos.Habits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.JsonPatch;

namespace DevHabit.Api.Controllers;

[ApiController]
[Route("habits")]
public sealed class HabitsController(ApplicationDbContext dbContext) : ControllerBase
{
 

    [HttpGet]
    public async Task<ActionResult<HabitDto>> GetHabits()
    {
    List<HabitDto> habits = await dbContext.Habits.AsNoTracking().MapHabitToDto()
 
 .ToListAsync();

        var habitsCollectionDto = new HabitsCollectionDto { Data = habits };

        return Ok(habitsCollectionDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HabitWithTagsDto>> GetHabit(string id)
    {
        HabitWithTagsDto? habit = await dbContext.Habits
            .AsNoTracking()
            .Where(h => h.Id == id)
            .MapHabitWithTagsToDto()
            .FirstOrDefaultAsync();

        if (habit is null)
        {
            return NotFound();
        }

        return Ok(habit);
    }

    [HttpPost]
    public async Task<ActionResult<HabitDto>> CreateHabit(
        CreateHabitDto createHabitDto
       )
    {
        Habit habit = createHabitDto.ToEntity();

        dbContext.Habits.Add(habit);
        await dbContext.SaveChangesAsync();
        HabitDto habitDto = habit.ToDto();

        return CreatedAtAction(nameof(GetHabit), new { id = habitDto.Id }, habitDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateHabit(string id, UpdateHabitDto updateHabitDto)
    {
        Habit? habit = await dbContext.Habits
            .FirstOrDefaultAsync(h => h.Id == id);

        if (habit is null)
            return NotFound();

        habit.UpdateFromDto(updateHabitDto);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult> PatchHabit(string id, JsonPatchDocument<HabitDto> patchDoc)
    {
        Habit? habit = await dbContext.Habits
            .FirstOrDefaultAsync(h => h.Id == id);

        if (habit is null)
            return NotFound();

        HabitDto habitDto = habit.ToDto();
        patchDoc.ApplyTo(habitDto,ModelState);

        if (!TryValidateModel(habitDto)) return ValidationProblem(ModelState);

        habit.Name = habitDto.Name;
        habit.Description = habitDto.Description;
        habit.UpdatedAtUtc = DateTime.UtcNow;
        //can map more and acan use extension method to map from dto to entity
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteHabit(string id)
    {
        Habit? habit = await dbContext.Habits
            .FirstOrDefaultAsync(h => h.Id == id);

        if (habit is null)
            return NotFound();

        dbContext.Habits.Remove(habit);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
