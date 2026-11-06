using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class EmployeeTypeConfig : IEntityTypeConfiguration<EmployeeType>
    {
        public void Configure(EntityTypeBuilder<EmployeeType> builder)
        {
            // المفتاح الأساسي
            builder.HasKey(et => et.Id);

            // بما أن النوع short، يمكننا جعل الـ Id يبدأ من 1 ويزداد تلقائياً
            builder.Property(et => et.Id)
                .ValueGeneratedOnAdd();

            // إعدادات الاسم
            builder.Property(et => et.Name)
                .IsRequired()
                .HasMaxLength(50); // طول مناسب لنوع الوظيفة

            // إضافة Index على الاسم لمنع التكرار (Unique)
            builder.HasIndex(et => et.Name)
                .IsUnique();

            // --- العلاقات ---

            // علاقة One-to-Many: نوع موظف واحد (مثل "Doctor") يمكن أن ينتمي إليه عدة موظفين
            builder.HasMany(et => et.Employees)
                .WithOne(e => e.EmployeeType)
                .HasForeignKey(e => e.EmployeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
