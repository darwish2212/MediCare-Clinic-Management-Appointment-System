using MediCare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(t => t.Slug)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasIndex(t => t.Slug)
               .IsUnique();

        builder.Property(t => t.SubscriptionPlan)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(t => t.SubscriptionStatus)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(t => t.Email)
               .HasMaxLength(150);

        builder.Property(t => t.Phone)
               .HasMaxLength(50);

        builder.Property(t => t.Address)
               .HasMaxLength(300);

        builder.Property(t => t.LogoUrl)
               .HasMaxLength(500);

        builder.HasMany(t => t.Doctors)
               .WithOne(d => d.Tenant)
               .HasForeignKey(d => d.TenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Patients)
               .WithOne(p => p.Tenant)
               .HasForeignKey(p => p.TenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Appointments)
               .WithOne(a => a.Tenant)
               .HasForeignKey(a => a.TenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Users)
               .WithOne(u => u.Tenant)
               .HasForeignKey(u => u.TenantId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
