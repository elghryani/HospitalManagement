using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Commands.Update
{
    public record UpdateSpecializationCommand(
        int Id,
        string Name
        ) : IRequest<Unit>;

}