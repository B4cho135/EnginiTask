using Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EnginiTask.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : Controller
    {
        private readonly IMediator _mediator;

        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetEmployeeQuery() { Id = id});

            return result.Match<IActionResult>(success => Ok(success), error => BadRequest(error));
        }
    }
}
