using MediatR;

namespace HospitalManagement.Application.Features.Patient.Queries.GetPatientProfile;

public record GetPatientProfileQuery() : IRequest<PatientProfileResponse>;
