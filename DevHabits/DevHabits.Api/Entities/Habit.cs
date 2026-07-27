namespace DevHabits.Api.Entities;

public class Habit
{
    public string Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public HabitType HabitType { get; set; }
    public Frequency Frequency { get; set; }
    public Target Target { get; set; }
    public HabitStatus HabitStatus { get; set; }
    public bool IsArchived { get; set; }
    public DateOnly? EndDate { get; set; }
    public MileStone? MileStone { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? LastCompletedAtUtc { get; set; }
}

public enum HabitStatus
{
    None = 0,
    OnGoing = 1,
    Completed = 2,
}

public enum HabitType
{
    None = 0,
    Binary = 1,
    Measurable = 2
}

public sealed class Frequency
{
    public FrequencyType FrequencyType { get; set; }
    public int TimesPerPeriod { get; set; }
}

public enum FrequencyType
{
    None = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3
}

public sealed class Target
{
    public int Value { get; set; }
    public string Unit { get; set; }
}

public sealed class MileStone
{
    public int Target { get; set; }
    public int Current { get; set; }
}
