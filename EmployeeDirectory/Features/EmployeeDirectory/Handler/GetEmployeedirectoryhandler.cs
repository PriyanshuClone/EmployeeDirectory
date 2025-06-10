using AutoMapper;
using EmployeeDirectory.Data;
using EmployeeDirectory.DTOs;
using EmployeeDirectory.Features.EmployeeDirectory.Queries;
using EmployeeDirectory.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Features.EmployeeDirectory.Handler
{
    public class GetEmployeedirectoryhandler : IRequestHandler<GetEmployeedirectoryquery, List<EmployeePersonalDetailFDto>>
    {

        private readonly EmployeeDirectoryContext _context;
        private readonly IMapper _mapper;


        public GetEmployeedirectoryhandler(EmployeeDirectoryContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
       

        public async Task<List<EmployeePersonalDetailFDto>> Handle(GetEmployeedirectoryquery request, CancellationToken cancellationToken)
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
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<EmployeePersonalDetailFDto>>(entities);  
        }

    }
}


