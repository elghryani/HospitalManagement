using FluentValidation.Validators;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Queries.GetAll
{
    public class GetSpecializationAllHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetSpecializationAllQuery, IEnumerable<SpecializationResponse>>
    {
        public async Task<IEnumerable<SpecializationResponse>> Handle(GetSpecializationAllQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<HospitalManagement.Domain.Entities.Specialization>()
                .GetAllProjectedAsync(s => new SpecializationResponse(s.Id,s.Name));

            

            
        }
    }
}
