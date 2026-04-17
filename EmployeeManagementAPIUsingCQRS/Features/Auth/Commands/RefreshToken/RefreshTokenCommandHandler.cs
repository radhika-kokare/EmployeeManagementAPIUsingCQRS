using EmployeeManagementAPIUsingCQRS.Data;
using EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.RefreshToken;
using EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs;
using EmployeeManagementAPIUsingCQRS.Models;
using EmployeeManagementAPIUsingCQRS.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPIUsingCQRS.Features.Auth.Commands.RefreshUserToken
{
    public class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, LoginResponseDto>
    {
        private readonly EmployeeManagementDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public RefreshTokenCommandHandler(
            EmployeeManagementDbContext context,
    ITokenService tokenService,
    IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> Handle(
    RefreshTokenCommand request,
    CancellationToken cancellationToken)
        {
            var storedToken = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x =>
                    x.Token == request.Dto.RefreshToken,
                    cancellationToken);

            if (storedToken == null)
                throw new Exception("Invalid refresh token");

            if (storedToken.IsRevoked || storedToken.Expires < DateTime.UtcNow)
                throw new Exception("Refresh token expired");

            // Revoke old token
            storedToken.IsRevoked = true;

            var newAccessToken =
                _tokenService.CreateAccessToken(storedToken.User);

            // This returns ENTITY
            var newRefreshToken = _tokenService.CreateRefreshToken();

            // Attach user
            newRefreshToken.UserId = storedToken.UserId;

            _context.RefreshTokens.Add(newRefreshToken);

            await _context.SaveChangesAsync(cancellationToken);

            return new LoginResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            };
        }
    
    }
}