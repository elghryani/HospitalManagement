using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Queries.GetAll
{
    public record SpecializationResponse(int Id, string Name);

}
