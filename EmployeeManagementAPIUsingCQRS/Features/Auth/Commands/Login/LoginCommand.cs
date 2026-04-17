using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Login
{
    public record LoginCommand(LoginRequestDto Dto)
       : IRequest<LoginResponseDto>;

}
