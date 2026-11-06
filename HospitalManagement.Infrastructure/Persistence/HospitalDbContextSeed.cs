using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.HospitalDb;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Persistence
{
    public static class HospitalDbContextSeed
    {
        public static async Task SeedDataAsync(HospitalDbContext context)
        {
            if (!await context.Nationalities.AnyAsync())
            {
                await context.Nationalities.AddAsync(Nationality.Create(0, "ليبي"));
            }

            if (!await context.EmployeeTypes.AnyAsync())
            {
                await context.EmployeeTypes.AddRangeAsync(
                    EmployeeType.Create("مدير المستشفى"),
                    EmployeeType.Create("دكتور"),
                    EmployeeType.Create("موظف استقبال"),
                    EmployeeType.Create("موظف خزينة")
                );
            }

            if (!await context.Roles.AnyAsync())
            {
                await context.Roles.AddRangeAsync(
                    Role.Create("Admin"),
                    Role.Create("Patient"),
                    Role.Create("Doctor"),
                    Role.Create("Receptionist"),
                    Role.Create("Accountant")
                );
            }

            await context.SaveChangesAsync();

            if (!await context.Employees.AnyAsync())
            {
                var adminRole = await context.Roles.AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Name == "Admin");

                var libyanNationality = await context.Nationalities.AsNoTracking()
                    .FirstOrDefaultAsync(n => n.Name == "ليبي");

                var adminType = await context.EmployeeTypes.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Name == "مدير المستشفى");

                if (adminRole != null && libyanNationality != null && adminType != null)
                {
                    var user = User.Create(
                        "Admin",
                        "0911781787",
                        BCrypt.Net.BCrypt.HashPassword("123456789"),
                        new DateOnly(1995, 7, 26),
                        libyanNationality.Id,
                        adminRole.Id
                    );

                    var employee = Employee.Create(user, DateTime.UtcNow, adminType.Id);

                    await context.Set<Admin>().AddAsync(Admin.Create(employee));

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}