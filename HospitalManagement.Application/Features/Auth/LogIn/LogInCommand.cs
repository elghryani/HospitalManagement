using MediatR;

namespace HospitalManagement.Application.Features.Auth.LogIn
{
    public record LogInCommand(string PhoneNumber, string Password) : IRequest<AuthDto>;

    public record AuthDto
    (
        int Id,
        int profileId,
        string Name,
        string Role,
        string Token
    );

}
