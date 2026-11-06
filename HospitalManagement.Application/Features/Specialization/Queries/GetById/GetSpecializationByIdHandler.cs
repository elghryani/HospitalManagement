using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Queries.GetById
{
    public class GetSpecializationByIdHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSpecializationByIdQuery, SpecializationResponse>
    {
        public async Task<SpecializationResponse> Handle(GetSpecializationByIdQuery request, CancellationToken cancellationToken)
        {
            var specialization = await unitOfWork.Repository<Domain.Entities.Specialization>()
                .GetProjectedAsync(s => s.Id == request.Id,s => new SpecializationResponse
                (
                    s.Id,
                    s.Name
                ));

            if (specialization is null)
            {
                throw new NotFoundException(nameof(HospitalManagement.Domain.Entities.Specialization), request.Id);
            }

            return specialization;

        }
    }


}
