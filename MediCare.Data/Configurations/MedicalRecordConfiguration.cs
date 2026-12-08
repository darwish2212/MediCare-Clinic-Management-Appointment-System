using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Symptoms)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(m => m.Diagnosis)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(m => m.TreatmentNotes)
               .HasMaxLength(4000);

        builder.HasMany(m => m.Attachments)
               .WithOne(a => a.MedicalRecord)
               .HasForeignKey(a => a.MedicalRecordId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Prescription)
               .WithOne(p => p.MedicalRecord)
               .HasForeignKey<Prescription>(p => p.MedicalRecordId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
