using EmployeeManagementAPIUsingCQRS.Models;

namespace EmployeeManagementAPIUsingCQRS.Services
{
    public interface ITokenService
    {
        string CreateAccessToken(AppUser user);
        RefreshToken CreateRefreshToken();
    }
}
