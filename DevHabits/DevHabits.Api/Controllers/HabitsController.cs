using System.Linq.Expressions;
using DevHabits.Api.Database;
using DevHabits.Api.Dtos.Habits;
using DevHabits.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevHabits.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class HabitsController(AppDbContext dbContext): ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HabitsCollectionDto>> GetHabits()
    {
        List<HabitDto> habits = await dbContext.Habits
            .Select(HabitMappings.ProjectToDto())
            .ToListAsync();
        return Ok(new HabitsCollectionDto(habits));
    }

    

    [HttpGet("{id}")]
    public async Task<ActionResult<HabitDto>> GetHabit(string id)
    {
        HabitDto habit = await dbContext.Habits
            .Where(x => x.Id == id)
            .Select(HabitMappings.ProjectToDto())
            .FirstOrDefaultAsync();

        if (habit == null)
        {
            return NotFound();
        }
        
        return Ok(habit);
    }

    [HttpPost]
    public async Task<ActionResult<HabitDto>> Create([FromBody] CreateHabitDto createHabitDto)
    {
        Habit habit = createHabitDto.ToEntity();
        dbContext.Habits.Add(habit);
        await dbContext.SaveChangesAsync();

        HabitDto habitDto = habit.ToDto();
        
        return CreatedAtAction(nameof(GetHabit), new { id = habitDto.Id }, habitDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, UpdateHabitDto updateHabitDto)
    {
        Habit habit = await dbContext.Habits.FirstOrDefaultAsync(x => x.Id == id);
        if (habit is null)
        {
            return NotFound();
        }

        habit.UpdateFromDto(updateHabitDto);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        int deletedCount = await dbContext.Habits
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        if (deletedCount == 0)
        {
            return NotFound();
        }
        
        return NoContent();
    }
    
    [HttpDelete("{id}/v2")]
    public async Task<ActionResult> DeleteV2(string id)
    {
        Habit toDelete = await dbContext.Habits
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();

        if (toDelete == null)
        {
            return NotFound();
        }
        
        dbContext.Habits.Remove(toDelete);
        
        await dbContext.SaveChangesAsync();
        
        return NoContent();
    }
}
