using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using EmployeeManagementAPIUsingCQRS.Models;
using EmployeeManagementAPIUsingCQRS.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using EmployeeManagementAPIUsingCQRS.Data;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.Login
{
    public class LoginCommandHandler
        : IRequestHandler<LoginCommand, LoginResponseDto>
    {
        private readonly EmployeeManagementDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public LoginCommandHandler(
    EmployeeManagementDbContext context,
    ITokenService tokenService,
    IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var user = await _context.AppUsers
                .FirstOrDefaultAsync(x => x.Username == request.Dto.Username, cancellationToken);

            if (user == null)
                throw new Exception("Invalid username or password");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                request.Dto.password,
                user.PasswordHash);

            if (!isPasswordValid)
                throw new Exception("Invalid username or password");
                
            var accessToken = _tokenService.CreateAccessToken(user);

            var refreshTokenString = _tokenService.CreateRefreshToken();

            var refreshTokenEntity = new Models.RefreshToken
            {
                Token = refreshTokenString.Token,
                Expires = DateTime.UtcNow.AddDays(
                    Convert.ToDouble(_configuration["Jwt:RefreshTokenDurationInDays"]!)),
                IsRevoked = false,
                UserId = user.Id
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync(cancellationToken);

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenString.Token
            };
        }
    }
}