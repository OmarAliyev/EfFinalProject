using EfFinalProj.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EfFinalProj.Context.Configurations;
public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
{
    public void Configure(EntityTypeBuilder<TimeSlot> builder)
    {
        builder.HasKey(ts => ts.Id);

        builder.Property(ts => ts.Range).IsRequired().HasMaxLength(20);
        builder.Property(ts => ts.IsReserved).IsRequired();

        builder.HasOne(ts => ts.Doctor)
               .WithMany(d => d.TimeSlots)
               .HasForeignKey(ts => ts.DoctorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ts => ts.Appointment)
               .WithMany(a => a.TimeSlots)
               .HasForeignKey(ts => ts.AppointmentId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}