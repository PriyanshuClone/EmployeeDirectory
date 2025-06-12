using EmployeeDirectory.Features.EmployeeDirectory.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeDirectoryController : ControllerBase
    {

        private readonly IMediator _mediator;

        public EmployeeDirectoryController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetEmployeeDirectory")]
        public async Task<IActionResult> GetEmployeeDirectory()
        {
            var result = await _mediator.Send(new GetEmployeedirectoryquery());
            return Ok(result);
        }


        
        [HttpGet("GetEmployeeDirectoryById")]
        public async Task<IActionResult> GetEmployeeDirectoryById(Guid employeeId)
        {
            var query = new Getemployeedirectorybyidquery { EmployeeId = employeeId };
            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return Ok(result);
        }
    }
}
