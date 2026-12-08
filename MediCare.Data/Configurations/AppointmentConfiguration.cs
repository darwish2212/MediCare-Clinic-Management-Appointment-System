using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AppointmentDateTime)
               .IsRequired();

        builder.Property(a => a.Fee)
               .HasPrecision(18, 2)
               .IsRequired();

        builder.Property(a => a.Notes)
               .HasMaxLength(1000);

        builder.Property(a => a.Status)
               .HasConversion<int>()
               .IsRequired();

        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDateTime });
        builder.HasIndex(a => new { a.PatientId, a.AppointmentDateTime });

        builder.HasOne(a => a.MedicalRecord)
               .WithOne(m => m.Appointment)
               .HasForeignKey<MedicalRecord>(m => m.AppointmentId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
