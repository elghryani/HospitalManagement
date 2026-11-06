using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Exceptions
{
    public class BaseException : Exception
    {
        public int statusCode { get; set; }
        protected BaseException(string message, int statusCode) : base(message)
        {
            this.statusCode = statusCode;
        }
    }
}
