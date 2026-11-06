namespace HospitalManagement.Application.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message, int statusCode) 
        : base(message, statusCode) { }
    }
}