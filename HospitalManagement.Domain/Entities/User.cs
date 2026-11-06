using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Domain.Entities
{
    public sealed class User
    {
        public int Id { get;private set; }
        public string? Name { get; private set; }
        public string? PhoneNumber { get; private set; }
        public string? Password { get; private set; }
        public DateOnly DateOfBirth { get; private set; }
        public short NationalityId { get; private set; }
        public short RoleId { get; private set; }

        // Navigation properties
        public Nationality? Nationality { get; set; }
        public Role? Role { get; private set; }
        public Employee? Employee { get; private set; }
        public Patient? Patient { get; private set; }

        private User() { }
        private User(string? name, string? phoneNumber, string? password, DateOnly dateOfBirth, short nationalityId, short roleId)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Password = password;
            DateOfBirth = dateOfBirth;
            NationalityId = nationalityId;
            RoleId = roleId;
        }

        public static User Create(string? name, string? phoneNumber, string? password, DateOnly dateOfBirth, short nationalityId, short roleId)
        {
            return new User(name, phoneNumber, password, dateOfBirth, nationalityId, roleId);
        }

        public void Update(string? name, string? phoneNumber, DateOnly dateOfBirth)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            DateOfBirth = dateOfBirth;
        }
    }
}
