using System.Security.Claims;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace HospitalManagement.Infrastructure.Implementations
{
    public class UserClaimsProvider(IHttpContextAccessor _httpContextAccessor) : IUserClaimsProvider
    {
        public string GetProfileId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst("profileId")?.Value ?? string.Empty;
        }

        public string GetUserId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        public string GetUserName()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        public string GetUserRole()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

    }
}