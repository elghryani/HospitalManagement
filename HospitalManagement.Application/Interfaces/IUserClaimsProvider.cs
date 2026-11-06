namespace HospitalManagement.Application.Interfaces;

public interface IUserClaimsProvider
{
    
    string GetUserId();
    string GetProfileId();
    string GetUserName();
    string GetUserRole();
}
