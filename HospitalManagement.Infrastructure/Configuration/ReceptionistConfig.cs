using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Configuration
{
    public class ReceptionistConfig : IEntityTypeConfiguration<Receptionist>
    {
        public void Configure(EntityTypeBuilder<Receptionist> builder)
        {
           
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                .ValueGeneratedOnAdd();

            
            builder.HasOne(r => r.Employee)
                .WithOne(e => e.Receptionist)
                .HasForeignKey<Receptionist>(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
