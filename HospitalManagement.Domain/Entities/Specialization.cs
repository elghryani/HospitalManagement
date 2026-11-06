using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Specialization
    {
        public short Id { get; private set; }
        public string? Name { get; private set; }
        public ICollection<Doctor> Doctors { get; private set; } = new List<Doctor>();


        private Specialization() { }

        private Specialization(string name)
        {
            Name = name;
        }

        public static Specialization Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Specialization name cannot be null or empty.");


            return new Specialization(name);
        }

        public void Update(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Specialization name cannot be null or empty.");

            Name = name;
        }

    }
}
