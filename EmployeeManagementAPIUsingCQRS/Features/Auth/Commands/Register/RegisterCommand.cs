using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Register
{
    public class RegisterCommand : IRequest<RegisterResponseDto>
    {
        public RegisterRequestDto Dto { get; set; } = null!;
    }
}
