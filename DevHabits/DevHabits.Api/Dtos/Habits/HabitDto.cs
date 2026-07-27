using DevHabits.Api.Entities;

namespace DevHabits.Api.Dtos.Habits;

public sealed class HabitsCollectionDto(List<HabitDto> habits)
{
    public List<HabitDto> Habits { get; set; } = habits;
}

public class HabitDto
{
    public required string Id { get; init; }
    public required string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public required HabitType HabitType { get; init; }
    public required FrequencyDto Frequency { get; init; }
    public required TargetDto Target { get; init; }
    public required HabitStatus HabitStatus { get; init; }
    public required bool IsArchived { get; init; }
    public required DateOnly? EndDate { get; init; }
    public MileStoneDto? MileStone { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
    public DateTime? LastCompletedAtUtc { get; init; }
}

public sealed class FrequencyDto
{
    public FrequencyType? FrequencyType { get; set; }
    public int? TimesPerPeriod { get; set; }
}

public sealed class TargetDto
{
    public int? Value { get; set; }
    public string Unit { get; set; }
}

public sealed class MileStoneDto
{
    public int? Target { get; set; }
    public int? Current { get; set; }
}
