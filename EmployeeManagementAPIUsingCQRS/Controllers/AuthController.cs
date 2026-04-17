using EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Login;
using EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.RefreshToken;
using EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Register;
using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPIUsingCQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var result = await _mediator.Send(new LoginCommand(dto));
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenRequestDto dto)
        {
            var result = await _mediator.Send(new RefreshTokenCommand(dto));
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _mediator.Send(new RegisterCommand { Dto = dto });

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }

}
