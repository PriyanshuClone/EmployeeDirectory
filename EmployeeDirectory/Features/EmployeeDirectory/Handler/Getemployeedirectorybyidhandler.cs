using AutoMapper;
using EmployeeDirectory.Data;
using EmployeeDirectory.DTOs;
using EmployeeDirectory.Features.EmployeeDirectory.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Features.EmployeeDirectory.Handler
{
    public class Getemployeedirectorybyidhandler : IRequestHandler<Getemployeedirectorybyidquery, EmployeePersonalDetailFDto>
    {

        private readonly EmployeeDirectoryContext _context;
        private readonly IMapper _mapper;


        public Getemployeedirectorybyidhandler(EmployeeDirectoryContext context , IMapper mapper)
        {
            _context = context; 
            _mapper = mapper;   
        }

        public  async Task<EmployeePersonalDetailFDto> Handle(Getemployeedirectorybyidquery request, CancellationToken cancellationToken)
        {
            var entities = await _context.EmployeePersonalDetails
                .Include(x => x.Employeedetails)
                    .ThenInclude(e => e.EmployeeDesignation)
                .Include(x => x.Employeedetails)
                    .ThenInclude(e => e.Employeedepartment)
                .Include(x => x.Employeedetails)
                    .ThenInclude(e => e.CompanyBranch)
                .Include(x => x.Employeedetails)
                    .ThenInclude(e => e.Contactdetails)
                       .Include(x => x.Employeedetails)
                    .ThenInclude(e => e.Company)
                    .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId, cancellationToken);

            return _mapper.Map<EmployeePersonalDetailFDto>(entities);
        }
    }
}
