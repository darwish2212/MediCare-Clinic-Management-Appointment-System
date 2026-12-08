using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.Icon).HasMaxLength(50).HasDefaultValue("bi-heart-pulse");

        builder.HasMany(s => s.Doctors)
               .WithOne(d => d.Specialization)
               .HasForeignKey(d => d.SpecializationId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
