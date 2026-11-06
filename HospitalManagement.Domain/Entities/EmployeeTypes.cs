
namespace HospitalManagement.Domain.Entities
{
    public sealed class EmployeeType
    {
        public short Id { get; private set; }
        public string? Name { get; private set; }
        public ICollection<Employee>? Employees { get; private set; }

        private EmployeeType() { }
        private EmployeeType(string? name)
        { 
            Name = name;
        }

        public static EmployeeType Create(string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Employee type name cannot be null or empty.", nameof(name));
            }
            return new EmployeeType(name);
        }
    }
}
