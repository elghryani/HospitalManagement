using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using MediatR;

namespace HospitalManagement.Application.Features.Patient.Queries.GetPatientProfile;

public class GetPatientProfileHandler(
    IUnitOfWork unitOfWork,
    IUserClaimsProvider userClaimsProvider)
    : IRequestHandler<GetPatientProfileQuery, PatientProfileResponse>
{
    public async Task<PatientProfileResponse> Handle(
        GetPatientProfileQuery request,
        CancellationToken cancellationToken)
    {
        var userIdValue = userClaimsProvider.GetUserId();
        if (string.IsNullOrEmpty(userIdValue) || !int.TryParse(userIdValue, out var userId))
            throw new UnauthorizedException("You are not authorized to access this resource.", 401);

        var profile = await unitOfWork.Repository<User>().GetProjectedAsync(
            predicate: u => u.Id == userId,
            selector: u => new PatientProfileResponse(
                u.Id,
                u.Name,
                u.PhoneNumber,
                u.DateOfBirth,
                u.Nationality.Name));

        if (profile is null)
            throw new NotFoundException(nameof(User), userId);

        return profile;
    }
}
