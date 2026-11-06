using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetDoctorBySpecializationId
{
    public record GetDoctorsQuery(int? SpecializationId) : IRequest<List<GetDoctorsResponse>>;

}
