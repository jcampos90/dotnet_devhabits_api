using DevHabits.Api.Entities;

namespace DevHabits.Api.Dtos.Habits;

public class UpdateHabitDto
{
    public required string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public required HabitType HabitType { get; init; }
    public required FrequencyDto Frequency { get; init; }
    public required TargetDto Target { get; init; }
    public required DateOnly? EndDate { get; init; }
    public UpdateMileStoneDto? MileStone { get; init; }
}

public sealed class UpdateMileStoneDto
{
    public int? Target { get; init; }
}
