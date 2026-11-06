

namespace HospitalManagement.Domain.Entities
{
    public sealed class Accountant
    {
        public int Id { get; private set; }
        public int EmployeeId { get; private set; }

        public Employee? Employee { get; private set; }
        private Accountant() { }

        private Accountant(Employee employee)
        {
            Employee = employee;
        }

        public static Accountant Create(Employee employee)
        {
            return new Accountant
            {
                Employee = employee
            };
        }
    }
}
