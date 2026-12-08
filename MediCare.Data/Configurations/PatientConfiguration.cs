using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.BloodGroup)
               .HasMaxLength(10);

        builder.Property(p => p.EmergencyContact)
               .HasMaxLength(50);

        builder.Property(p => p.Allergies)
               .HasMaxLength(1000);

        builder.Property(p => p.MedicalHistory)
               .HasMaxLength(2000);

        builder.HasOne(p => p.ApplicationUser)
               .WithOne(u => u.Patient)
               .HasForeignKey<Patient>(p => p.ApplicationUserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Appointments)
               .WithOne(a => a.Patient)
               .HasForeignKey(a => a.PatientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.MedicalRecords)
               .WithOne(m => m.Patient)
               .HasForeignKey(m => m.PatientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Prescriptions)
               .WithOne(pr => pr.Patient)
               .HasForeignKey(pr => pr.PatientId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
