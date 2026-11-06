
namespace HospitalManagement.Domain.Entities
{
    public sealed class Employee 
    {
        public int Id { get;private set; }
        public DateTime HireDate { get; private set; }
        public int UserId { get; private set; }
        public short? EmployeeTypeId { get; private set; }

        // navigation 
        public User? User { get; private set; }
        public EmployeeType? EmployeeType { get; private set; }
        public Doctor? Doctor { get; private set; }
        public Receptionist? Receptionist { get; private set; }
        public Accountant? Accountant { get; private set; }
        public Admin? Admin { get; private set; }


        private Employee() { }
        private Employee(User user, DateTime hireDate, short? employeeTypeId)
        {
            HireDate = hireDate;
            User = user;
            EmployeeTypeId = employeeTypeId;
        }

       

        private static bool ValidateHireDate(DateTime dateTime)
        {
            return dateTime <= DateTime.Now;
        }

        public static Employee Create(User user,  DateTime hireDate, short? employeeTypeId)
        {
            if (!ValidateHireDate(hireDate))
                throw new Exception("Hire date cannot be in the future.");

            if(user == null)
                throw new Exception("User cannot be null.");

            return new Employee(user, hireDate, employeeTypeId);
        }

    }
}
