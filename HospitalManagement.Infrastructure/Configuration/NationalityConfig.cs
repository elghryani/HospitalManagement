using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class NationalityConfig : IEntityTypeConfiguration<Nationality>
    {
        public void Configure(EntityTypeBuilder<Nationality> builder)
        {
            // المفتاح الأساسي
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id)
                .ValueGeneratedOnAdd();

            // إعدادات الاسم
            builder.Property(n => n.Name)
                .IsRequired()
                .HasMaxLength(50); // طول مناسب للاسم

            // إضافة Index على الاسم لمنع التكرار (Unique)
            builder.HasIndex(n => n.Name)
                .IsUnique();

            // --- العلاقات ---

            // علاقة One-to-Many: الجنسية يمكن أن ينتمي إليها عدة موظفين
            builder.HasMany(n => n.Users)
                .WithOne(e => e.Nationality)
                .HasForeignKey(e => e.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}