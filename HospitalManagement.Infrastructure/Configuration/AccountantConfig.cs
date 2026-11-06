using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class AccountantConfig : IEntityTypeConfiguration<Accountant>
    {
        public void Configure(EntityTypeBuilder<Accountant> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                   .IsRequired()
                   .ValueGeneratedOnAdd();



            builder.HasOne(a => a.Employee)
                   .WithOne(e => e.Accountant)
                   .HasForeignKey<Accountant>(a => a.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
