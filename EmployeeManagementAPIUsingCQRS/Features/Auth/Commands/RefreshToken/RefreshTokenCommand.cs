using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.RefreshToken
{
    public record RefreshTokenCommand(RefreshTokenRequestDto Dto)
        : IRequest<LoginResponseDto>;

}
