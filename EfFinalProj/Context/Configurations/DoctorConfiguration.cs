using EfFinalProj.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EfFinalProj.Context.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name).IsRequired().HasMaxLength(50);
        builder.Property(d => d.Surname).IsRequired().HasMaxLength(50);
        builder.Property(d => d.Experience).IsRequired();

        builder.HasMany(d => d.TimeSlots)
               .WithOne(ts => ts.Doctor)
               .HasForeignKey(ts => ts.DoctorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Appointments)
               .WithOne(a => a.Doctor)
               .HasForeignKey(a => a.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}