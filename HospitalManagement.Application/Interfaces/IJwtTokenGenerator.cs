namespace HospitalManagement.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(string userId, string profileId, string userName, string role);
}
