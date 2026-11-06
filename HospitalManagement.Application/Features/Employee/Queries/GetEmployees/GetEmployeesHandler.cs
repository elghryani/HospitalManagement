using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployees
{
    public class GetEmployeesHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetEmployeesQuery, List<GetEmployeesResponse>>
    {
        public async Task<List<GetEmployeesResponse>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            // التحقق مما إذا كان الفلتر فارغاً لتجنب المقارنات غير الضرورية
            bool isFilterEmpty = request.EmployeeTypeId == null;

            var rows = await _unitOfWork.Repository<Domain.Entities.Employee>().GetAllProjectedAsync(
                // 1. الإسقاط (Projection)
                e => new GetEmployeesResponse(
                    e.Id,
                    e.User!.Name,
                    e.User!.PhoneNumber,
                    e.EmployeeTypeId!.Value
                ),
                    // 2. الفلتر الذكي
                    // ملاحظة: الـ Entity Framework سيقوم بترجمة هذا التعبير إلى SQL WHERE clause
                    // أولاً: استثناء الأدوار غير المطلوبة (الآدمن والدكتور)
                    d =>
                    d.EmployeeTypeId != (short)enEmployeeType.Admin &&
                    d.EmployeeTypeId != (short)enEmployeeType.Doctor &&
                ( isFilterEmpty || d.EmployeeTypeId == request.EmployeeTypeId)
            );

            return rows.ToList();
        }
    }
}