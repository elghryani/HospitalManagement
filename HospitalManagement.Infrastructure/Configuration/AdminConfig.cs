using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class AdminConfig : IEntityTypeConfiguration<Admin>
    {
        public void Configure(EntityTypeBuilder<Admin> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();
                

            // علاقة One-to-One: الآدمن هو موظف بسجل فريد
            builder.HasOne(a => a.Employee)
                .WithOne(e => e.Admin)
                .HasForeignKey<Admin>(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
