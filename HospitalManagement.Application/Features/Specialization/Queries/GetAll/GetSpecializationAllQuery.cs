using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Queries.GetAll
{
    public class GetSpecializationAllQuery : IRequest<IEnumerable<SpecializationResponse>>;
    
}
