using EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Create_Employee;
using EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Delete_Employee;
using EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Update_Employee;
using EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.Get_All_Employees;
using EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.GetEmployeeById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPIUsingCQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteEmployeeCommand(id));

            if (!result)
                return NotFound("Employee not found");

            return Ok("Employee deleted successfully");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateEmployeeCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Employee not found");

            return Ok("Employee updated successfully");
        }
    }
}
