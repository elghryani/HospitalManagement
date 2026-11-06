using HospitalManagement.Application.Exceptions;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;
using PatientEntity = HospitalManagement.Domain.Entities.Patient;
using EmployeeEntity = HospitalManagement.Domain.Entities.Employee;
using DoctorEntity = HospitalManagement.Domain.Entities.Doctor;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Features.Auth.LogIn
{
    public class LogInHandler : IRequestHandler<LogInCommand, AuthDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IPasswordHasher _passwordHasher;

        public LogInHandler(
            IUnitOfWork unitOfWork,
            IJwtTokenGenerator jwtTokenGenerator,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthDto> Handle(LogInCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Repository<User>()
                .GetFirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (user == null)
                throw new UnauthorizedException("Invalid phone number or password.", 401);

            bool isPasswordValid = _passwordHasher.Verify(request.Password, user.Password);
            if (!isPasswordValid)
                throw new UnauthorizedException("Invalid phone number or password.", 401);

            int profileId;

            var roleName = Enum.GetName(typeof(enRole), user.RoleId);

            if(roleName == "Patient"){
                profileId = await _unitOfWork.Repository<Domain.Entities.Patient>().GetProjectedAsync(p => p.UserId == user.Id, p => p.Id);
            }else{
                var employeeId = await _unitOfWork.Repository<Domain.Entities.Employee>().GetProjectedAsync(e => e.UserId == user.Id, e => e.Id);
                profileId = await ResolveProfileIdAsync(employeeId, roleName);
            }

            if (profileId == 0)
                throw new UnauthorizedException("Account profile is missing. Contact administrator.", 401);

            var token = _jwtTokenGenerator.GenerateToken(
                user.Id.ToString(),
                profileId.ToString(),
                user.Name ?? string.Empty,
                roleName);

            return new AuthDto(
                user.Id,
                profileId,
                user.Name ?? string.Empty,
                roleName,
                token);
        }

        private async Task<int> ResolveProfileIdAsync(int employeeId, string roleName)
        {

          switch (roleName){
            case "Admin":
                return await _unitOfWork.Repository<Domain.Entities.Admin>().GetProjectedAsync(a => a.EmployeeId == employeeId, a => a.Id);
            case "Doctor":
                return await _unitOfWork.Repository<Domain.Entities.Doctor>().GetProjectedAsync(d => d.EmployeeId == employeeId, d => d.Id);
            case "Receptionist":
                return await _unitOfWork.Repository<Domain.Entities.Receptionist>().GetProjectedAsync(r => r.EmployeeId == employeeId, r => r.Id);
            case "Accountant":
                return await _unitOfWork.Repository<Domain.Entities.Accountant>().GetProjectedAsync(a => a.EmployeeId == employeeId, a => a.Id);
            default:
                return 0;
        }
        }
    }
}
