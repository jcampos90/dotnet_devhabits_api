using System.Linq.Expressions;
using DevHabits.Api.Entities;

namespace DevHabits.Api.Dtos.Habits;

internal static class HabitMappings
{
    public static Habit ToEntity(this CreateHabitDto dto)
    {
        Habit habit = new()
        {
            Id = $"h_{Guid.CreateVersion7()}",
            Name = dto.Name,
            Description = dto.Description,
            HabitType = dto.HabitType,
            Frequency = new Frequency
            {
                FrequencyType = dto.Frequency.FrequencyType ?? 0,
                TimesPerPeriod = dto.Frequency.TimesPerPeriod ?? 0,
            },
            Target = new Target
            {
                Value = dto.Target.Value ?? 0,
                Unit = dto.Target.Unit,
            },
            HabitStatus = HabitStatus.OnGoing,
            IsArchived = false,
            EndDate = dto.EndDate,
            MileStone = dto.MileStone is not null
                ? new MileStone
                {
                    Target = dto.MileStone.Target ?? 0,
                    Current = 0,
                }
                : null,
            CreatedAtUtc = DateTime.UtcNow,
        };
        return habit;
    }
    
    internal static HabitDto ToDto(this Habit habit)
    {
        return new HabitDto
        {
            Id =  habit.Id,
            Name = habit.Name,
            Description = habit.Description,
            HabitType = habit.HabitType,
            Frequency = new FrequencyDto()
            {
                FrequencyType =  habit.Frequency.FrequencyType,
                TimesPerPeriod =  habit.Frequency.TimesPerPeriod
            },
            Target = new TargetDto
            {
                Unit = habit.Target.Unit,
                Value =   habit.Target.Value
            },
            HabitStatus = habit.HabitStatus,
            IsArchived =  habit.IsArchived,
            EndDate =  habit.EndDate,
            MileStone =   habit.MileStone != null ? new MileStoneDto
            {
                Target =   habit.MileStone.Target,
                Current =  habit.MileStone.Current
            } : null,
            CreatedAtUtc =   habit.CreatedAtUtc,
            UpdatedAtUtc =   habit.UpdatedAtUtc,
            LastCompletedAtUtc =   habit.LastCompletedAtUtc
        };
    }
    
    internal static Expression<Func<Habit, HabitDto>> ProjectToDto()
    {
        return x => x.ToDto();
    }
    
    public static void UpdateFromDto(
        this Habit habit, 
        UpdateHabitDto dto)
    {
        habit.Name = dto.Name;
        habit.Description = dto.Description;
        habit.HabitType = dto.HabitType;
        habit.Frequency = new Frequency
        {
            FrequencyType = dto.Frequency.FrequencyType ?? 0,
            TimesPerPeriod = dto.Frequency.TimesPerPeriod ?? 0,
        };
        habit.Target = new Target
        {
            Value = dto.Target.Value ?? 0,
            Unit = dto.Target.Unit,
        };
        habit.HabitStatus = HabitStatus.OnGoing;
        habit.IsArchived = false;
        habit.EndDate = dto.EndDate;
        habit.MileStone = dto.MileStone is not null
            ? new MileStone
            {
                Target = dto.MileStone.Target ?? 0,
            }
            : null;
        habit.UpdatedAtUtc = DateTime.UtcNow;
    }

}
