using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.DayOfWeek)
               .IsRequired();

        builder.Property(s => s.StartTime)
               .IsRequired();

        builder.Property(s => s.EndTime)
               .IsRequired();

        builder.Property(s => s.SlotDurationMinutes)
               .HasDefaultValue(30);

        builder.HasIndex(s => new { s.DoctorId, s.DayOfWeek });
    }
}
