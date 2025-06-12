using EmployeeDirectory.DTOs;
using MediatR;

namespace EmployeeDirectory.Features.EmployeeDirectory.Queries
{
    public class Getemployeedirectorybyidquery : IRequest<EmployeePersonalDetailFDto>
    {
        public Guid EmployeeId { get; set; }

    }
}
