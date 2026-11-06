using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Nationality
    {
        public short Id { get;private set; }
        public string? Name { get; private set; }
        public ICollection<User> Users { get; private set; } = new List<User>();

        private Nationality() { }
        private Nationality(short id, string? name)
        {
            Id = id;
            Name = name;
        }

        public static Nationality Create(short id, string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Nationality name cannot be null or empty.", nameof(name));
            }
            return new Nationality(id, name);
            
        }
    }
}
