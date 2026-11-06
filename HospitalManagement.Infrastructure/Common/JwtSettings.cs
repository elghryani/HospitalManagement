namespace HospitalManagement.Infrastructure.Common;

public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public short ExpiryMinutes { get; set; }
    public string Secret { get; set; } = string.Empty;
}