using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class SpecializationConfig : IEntityTypeConfiguration<Specialization>
    {
        public void Configure(EntityTypeBuilder<Specialization> builder)
        {
            builder.HasKey(s => s.Id);

            // توليد الرقم تلقائياً
            builder.Property(s => s.Id)
                .ValueGeneratedOnAdd();

            // إعدادات الاسم
            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            // منع تكرار اسم التخصص
            builder.HasIndex(s => s.Name)
                .IsUnique();

            // --- العلاقات (Relationships) ---

            // علاقة One-to-Many: التخصص الواحد يحتوي على العديد من الأطباء
            builder.HasMany(s => s.Doctors)
                .WithOne(d => d.Specialization)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
