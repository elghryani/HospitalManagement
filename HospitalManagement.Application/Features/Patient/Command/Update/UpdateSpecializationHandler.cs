using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using MediatR;

namespace HospitalManagement.Application.Features.Patient.Command.Update;

public class UpdatePatientHandler(
    IUnitOfWork unitOfWork,
    IUserClaimsProvider userClaimsProvider)
    : IRequestHandler<UpdatePatientCommand, bool>
{
    public async Task<bool> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
    {
        var userIdValue = userClaimsProvider.GetUserId();
        if (string.IsNullOrEmpty(userIdValue) || !int.TryParse(userIdValue, out var userId))
            throw new UnauthorizedException("You are not authorized to update this profile.", 401);

        var patient = await unitOfWork.Repository<Domain.Entities.Patient>()
            .GetFirstOrDefaultAsync(
                p => p.UserId == userId,
                p => p.User!);

        if (patient is null)
            throw new NotFoundException(nameof(Domain.Entities.Patient), userId);

        patient.Update(request.Name, request.PhoneNumber, request.DateOfBirth);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
