using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Instructions)
               .HasMaxLength(2000);

        builder.HasOne(p => p.MedicalRecord)
               .WithOne(m => m.Prescription)
               .HasForeignKey<Prescription>(p => p.MedicalRecordId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Items)
               .WithOne(i => i.Prescription)
               .HasForeignKey(i => i.PrescriptionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Tenant)
               .WithMany(t => t.Prescriptions)
               .HasForeignKey(p => p.TenantId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
