using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Patient
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }

        // Navigation Properties
        public User? User { get; private set; }
        public ICollection<Appointment> Appointments { get; private set; } = new List<Appointment>();

        private Patient() { }
        private Patient(User user)
        {
            User = user;
        }

        public static Patient Create(User user)
        {
            if (user == null)
                throw new Exception("User cannot be null.");
            return new Patient(user);
        }
        public void Update(string? name, string? phoneNumber, DateOnly dateOfBirth)
        {
          User.Update(name, phoneNumber, dateOfBirth);
        }
    }
}
