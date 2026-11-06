using MediatR;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Features.Employee.Command.CreateEmployee
{
    public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public CreateEmployeeHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<int> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            // 1. التحقق من عدم تكرار رقم الهاتف
            if (await _unitOfWork.Repository<User>().AnyAsync(x => x.PhoneNumber == request.PhoneNumber))
            {
                throw new DuplicatePhoneNumberException("Phone number is already in use.");
            }

            // 2. تحديد الـ IDs بناءً على النوع (الربط بين الكود والداتابيز)
            var (roleId, employeeTypeId) = request.EmployeeTypeId switch
            {
                (short)enEmployeeType.Receptionist => ((short)4, (short)3),
                (short)enEmployeeType.Accountant   => ((short)5, (short)4),
                _ => throw new BadRequestException("Invalid employee type", 400)
            };

            // 3. إنشاء كيان المستخدم (User Entity)
            var user = User.Create(
                request.Name,
                request.PhoneNumber,
                _passwordHasher.Hash(request.Password),
                request.DateOfBirth,
                request.NationalityId,
                roleId);

            await _unitOfWork.Repository<User>().AddAsync(user);

            // 4. إنشاء كيان الموظف (Employee Entity)
            // ملاحظة: استخدمنا المسار الكامل Domain.Entities.Employee 
            // لتجنب خطأ CS0118 (التضارب بين الـ Namespace والـ Class)
            var employee = HospitalManagement.Domain.Entities.Employee.Create(
                user, 
                DateTime.UtcNow, 
                employeeTypeId);

            await _unitOfWork.Repository<HospitalManagement.Domain.Entities.Employee>().AddAsync(employee);

            if (employeeTypeId == (short)enEmployeeType.Receptionist)
            {
                var receptionist = HospitalManagement.Domain.Entities.Receptionist.Create(employee);
                await _unitOfWork.Repository<Receptionist>().AddAsync(receptionist);
            }
            else{
                var accountant = HospitalManagement.Domain.Entities.Accountant.Create(employee);
                await _unitOfWork.Repository<Accountant>().AddAsync(accountant);
            }
               

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.Id;
        }
    }
}