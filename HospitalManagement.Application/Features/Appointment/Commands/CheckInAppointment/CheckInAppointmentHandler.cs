using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CheckInAppointment
{
    public class CheckInAppointmentHandler : IRequestHandler<CheckInAppointmentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserClaimsProvider _userClaimsProvider;
        public CheckInAppointmentHandler(IUnitOfWork unitOfWork, IUserClaimsProvider userClaimsProvider)
        {
            _unitOfWork = unitOfWork;
            _userClaimsProvider = userClaimsProvider;
        }

        public async Task<bool> Handle(CheckInAppointmentCommand request, CancellationToken cancellationToken)
        {
            var userRole = (enRole)Enum.Parse(typeof(enRole), _userClaimsProvider.GetUserRole());

        if (userRole != enRole.Receptionist)
            throw new UnauthorizedException("You are not authorized to check in appointments.", 401);
            

            var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetFirstOrDefaultAsync(a => a.Id == request.Id);

            if (appointment is null)
                throw new NotFoundException(nameof(Domain.Entities.Appointment), 404);

            appointment.CheckIn();

            _unitOfWork.Repository<Domain.Entities.Appointment>().Update(appointment);

            return await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
