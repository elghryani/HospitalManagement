namespace HospitalManagement.Application.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string entityName, int key) :
            base(entityName, key) { }
    }
}
