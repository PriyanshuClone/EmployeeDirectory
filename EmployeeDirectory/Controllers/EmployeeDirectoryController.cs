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


        [HttpGet("GetAllAttendanceSources")]
        public async Task<IActionResult> GetAllAttendanceSources()
        {
            var result = await _mediator.Send(new GetEmployeedirectoryquery());
            return Ok(result);
        }


        //
        [HttpGet("GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(Guid employeeId)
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
