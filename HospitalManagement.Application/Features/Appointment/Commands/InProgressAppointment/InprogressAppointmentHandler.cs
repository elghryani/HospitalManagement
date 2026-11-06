using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.InProgressAppointment
{
    public class InprogressAppointmentHandler : IRequestHandler<InProgressAppointmentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public InprogressAppointmentHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(InProgressAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetFirstOrDefaultAsync(a => a.Id == request.Id);
            if (appointment is null)
            {
                throw new NotFoundException("Appointment not found", 404);
            }
            appointment.InProgress();
            _unitOfWork.Repository<Domain.Entities.Appointment>().Update(appointment);
            return await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;
            
        }
    }
}