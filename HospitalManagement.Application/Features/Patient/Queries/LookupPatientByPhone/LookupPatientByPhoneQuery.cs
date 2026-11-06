using MediatR;

namespace HospitalManagement.Application.Features.Patient.Queries.LookupPatientByPhone
{
    public record LookupPatientByPhoneQuery(string Phone) : IRequest<LookupPatientByPhoneResponse?>;
}
