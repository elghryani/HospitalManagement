using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class DoctorConfig : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            builder.Property(d => d.ConsultationFee)
               .HasColumnType("decimal(18,2)")
               .IsRequired();


            builder.HasOne(d => d.Employee)
                .WithOne(e => e.Doctor)
                .HasForeignKey<Doctor>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
