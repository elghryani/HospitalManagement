using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Receptionist
    {
        public int Id { get; private set; }
        public int EmployeeId { get; private set; }
        public Employee? Employee { get; private set; }

        private Receptionist() { }
        private Receptionist(Employee employee)
        {
            Employee = employee;
        }

        public static Receptionist Create(Employee employee)
        {
            if (employee == null)
                throw new Exception("Employee cannot be null.");

            return new Receptionist(employee);
            
        }


    }
}
