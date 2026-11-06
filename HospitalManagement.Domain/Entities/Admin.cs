namespace HospitalManagement.Domain.Entities
{
    public class Admin
    {
        public short Id { get;private set; }
        public int EmployeeId { get;private set; }
        public Employee? Employee { get;private set; }
        private Admin() { }
        private Admin(Employee employee)
        {
            Employee = employee;
        }
        public static Admin Create(Employee employee) 
        {
            if (employee == null)
            {
                throw new Exception("Employee cannot be null");
            }
            return new Admin(employee);
        }

    }
}
