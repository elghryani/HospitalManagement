using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetDoctorById
{
    public record GetDoctorByIdQuery(int DoctorId) : IRequest<DoctorResponse>;
    
}