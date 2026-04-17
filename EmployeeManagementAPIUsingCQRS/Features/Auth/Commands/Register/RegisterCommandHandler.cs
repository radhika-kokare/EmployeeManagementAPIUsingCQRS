using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using EmployeeManagementAPIUsingCQRS.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPIUsingCQRS.Data;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, RegisterResponseDto>
    {
        private readonly EmployeeManagementDbContext _context;

        public RegisterCommandHandler(EmployeeManagementDbContext context)
        {
            _context = context;
        }

        public async Task<RegisterResponseDto> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            var existingUser = await _context.AppUsers
                .FirstOrDefaultAsync(x => x.Username == request.Dto.Username,
                                     cancellationToken);

            
            if (existingUser != null)
            {
                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "Username already exists"
                };
            }

            var hashedPassword = BCrypt.Net.BCrypt
                .HashPassword(request.Dto.Password);

            var user = new AppUser
            {
                Username = request.Dto.Username,
                PasswordHash = hashedPassword
            };

            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return new RegisterResponseDto
            {
                Success = true,
                Message = "User registered successfully"
            };
        }
    }
}