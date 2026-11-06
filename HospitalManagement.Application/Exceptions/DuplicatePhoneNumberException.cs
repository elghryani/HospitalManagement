using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Exceptions
{
    public class DuplicatePhoneNumberException : BaseException
    {
        public DuplicatePhoneNumberException(string PhoneNumber)
            : base($"Phone number '{PhoneNumber}' is already in use.", 400)
        {
        }
    }
}
