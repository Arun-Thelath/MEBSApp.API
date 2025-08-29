using MEBSApp.Application.Queries.GetEmployeeLeaveAccess;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MEBSApp.API.Controllers.EmployeeLeaveAcess
{
    [Route("api/[Controller]")]
    [ApiController]
    public class EmployeeLeaveAcessController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeLeaveAcessController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("GetEmployeeLeaveAccess")]
        public async Task<IActionResult> GetEmployeeLeaveAccess([FromQuery] GetEmployeeLeaveAccessQuery employeeLeaveAccessQuery)
        {
            var result = await _mediator.Send(employeeLeaveAccessQuery);
            return Ok(result);
        }
    }
}
