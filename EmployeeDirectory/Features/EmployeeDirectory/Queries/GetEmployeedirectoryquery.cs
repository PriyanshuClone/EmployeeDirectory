using EmployeeDirectory.DTOs;
using MediatR;

namespace EmployeeDirectory.Features.EmployeeDirectory.Queries
{
   public class GetEmployeedirectoryquery : IRequest<List<EmployeePersonalDetailFDto>> { }
    
}
