using HospitalManagement.Application.Exceptions;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;
using EmployeeEntity = HospitalManagement.Domain.Entities.Employee;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Features.Employee.Command.DeleteEmployee
{
    public class DeleteEmployeeHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<DeleteEmployeeCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<EmployeeEntity>().GetFirstOrDefaultAsync(
                e => e.Id == request.EmployeeId,
                e => e.User!,
                e => e.Receptionist!,
                e => e.Accountant!);

            if (employee?.User == null)
                throw new NotFoundException("Employee not found", 404);

            var roleId = employee.User.RoleId;
            if (roleId != (short)enRole.Receptionist && roleId != (short)enRole.Accountant)
                throw new BadRequestException("Only receptionist or accountant employees can be deleted with this endpoint.", 400);

            if (employee.Receptionist != null)
                _unitOfWork.Repository<Receptionist>().Delete(employee.Receptionist);

            if (employee.Accountant != null)
                _unitOfWork.Repository<Accountant>().Delete(employee.Accountant);

            _unitOfWork.Repository<EmployeeEntity>().Delete(employee);
            _unitOfWork.Repository<User>().Delete(employee.User);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
