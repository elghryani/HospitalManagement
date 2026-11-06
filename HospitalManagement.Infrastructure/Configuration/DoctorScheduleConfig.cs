using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class DoctorScheduleConfig : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(ds => ds.Id);
            builder.Property(ds => ds.Id)
                .ValueGeneratedOnAdd();

           
            builder.Property(ds => ds.Day)
                .IsRequired()
                .HasConversion<string>() 
                .HasMaxLength(15);

            builder.Property(ds => ds.StartTime)
                .IsRequired();

            builder.Property(ds => ds.EndTime)
                .IsRequired();

            builder.Property(ds => ds.SlotDurationInMinutes)
                .IsRequired();
                

            // إعدادات الاستراحة (اختيارية)
            builder.Property(ds => ds.BreakStartTime)
                .IsRequired();

            builder.Property(ds => ds.BreakDurationInMinutes)
                .IsRequired();
                

            // --- العلاقات (Relationships) ---

            // علاقة One-to-Many: الطبيب لديه عدة جداول (أيام مختلفة)
            builder.HasOne(ds => ds.Doctor)
                .WithMany(d => d.DoctorSchedules)
                .HasForeignKey(ds => ds.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            // علاقة One-to-Many: جدول اليوم الواحد يمتلك عدة مواعيد محجوزة
            builder.HasMany(ds => ds.Appointments)
                .WithOne(a => a.DoctorSchedule)
                .HasForeignKey(a => a.DoctorScheduleId)
                .OnDelete(DeleteBehavior.Restrict); // نمنع حذف الجدول إذا كان مرتبطاً بمواعيد محجوزة
        }
    }
}
