using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AppointmentConfig : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedOnAdd();

        // التوقيت
        builder.Property(a => a.SlotStartTime).IsRequired();
        builder.Property(a => a.AppointmentDate).IsRequired();
        builder.Property(a => a.CreatedAt).IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.PaymentMethod)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.PaidAt);

        builder.Property(a => a.IsPaid)
            .HasDefaultValue(false)
            .IsRequired();
        // Constraint to prevent overlapping appointments for the same doctor
        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.SlotStartTime })
            .IsUnique();

        // العلاقات (One-to-Many)
        builder.HasOne(p => p.Patient)
            .WithMany(a => a.Appointments)
            .HasForeignKey(p => p.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Doctor)
            .WithMany(a => a.Appointments)
            .HasForeignKey(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ds => ds.DoctorSchedule)
            .WithMany(a => a.Appointments)
            .HasForeignKey(ds => ds.DoctorScheduleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}