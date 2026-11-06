using MediatR;

namespace HospitalManagement.Application.Features.Auth
{
    public record RegisterPatientCommand(
     string Name,
     string PhoneNumber,
     string Password,
     DateOnly DateOfBirth,
     short NationalityId
 ) : IRequest<bool>;
}
