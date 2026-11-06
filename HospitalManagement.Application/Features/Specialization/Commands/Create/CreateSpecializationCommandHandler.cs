using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Commands.Create
{
    public class CreateSpecializationCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateSpecializationCommand, int>
    {


        public async Task<int> Handle(CreateSpecializationCommand request, CancellationToken cancellationToken)
        {
           var specialization = Domain.Entities.Specialization.Create(request.Name);

            await unitOfWork.Repository<Domain.Entities.Specialization>().AddAsync(specialization);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return specialization.Id;
        }
    }
}
