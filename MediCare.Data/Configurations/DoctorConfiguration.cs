using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.ConsultationFee)
               .HasPrecision(18, 2)
               .IsRequired();

        builder.Property(d => d.Bio)
               .HasMaxLength(1500);

        builder.HasOne(d => d.ApplicationUser)
               .WithOne(u => u.Doctor)
               .HasForeignKey<Doctor>(d => d.ApplicationUserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Schedules)
               .WithOne(s => s.Doctor)
               .HasForeignKey(s => s.DoctorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Appointments)
               .WithOne(a => a.Doctor)
               .HasForeignKey(a => a.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.MedicalRecords)
               .WithOne(m => m.Doctor)
               .HasForeignKey(m => m.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Prescriptions)
               .WithOne(p => p.Doctor)
               .HasForeignKey(p => p.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
