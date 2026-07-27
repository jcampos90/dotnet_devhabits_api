using DevHabits.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevHabits.Api.Database.Configurations;

public class HabitConfiguration: IEntityTypeConfiguration<Habit>
{
    public void Configure(EntityTypeBuilder<Habit> builder)
    {
        builder.ToTable("Habits");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasMaxLength(500);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.OwnsOne(x => x.Frequency);
        builder.OwnsOne(x => x.Target, target =>
        {
            target.Property(x => x.Unit).HasMaxLength(100);
        });
        builder.OwnsOne(x => x.MileStone);
    }
}
