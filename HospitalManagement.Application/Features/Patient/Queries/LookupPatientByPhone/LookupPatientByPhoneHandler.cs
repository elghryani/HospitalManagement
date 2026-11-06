using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;
using PatientEntity = HospitalManagement.Domain.Entities.Patient;

namespace HospitalManagement.Application.Features.Patient.Queries.LookupPatientByPhone
{
    public class LookupPatientByPhoneHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<LookupPatientByPhoneQuery, LookupPatientByPhoneResponse?>
    {
        public async Task<LookupPatientByPhoneResponse?> Handle(
            LookupPatientByPhoneQuery request,
            CancellationToken cancellationToken)
        {
            var rolePatient = (short)enRole.Patient;

            return await _unitOfWork.Repository<PatientEntity>().GetProjectedAsync(
                p => p.User != null
                     && p.User.PhoneNumber == request.Phone
                     && p.User.RoleId == rolePatient,
                p => new LookupPatientByPhoneResponse(
                    p.Id,
                    p.User!.Name ?? string.Empty,
                    p.User.PhoneNumber ?? string.Empty));
        }
    }
}
