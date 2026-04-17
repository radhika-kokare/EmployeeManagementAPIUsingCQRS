namespace EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;

        public string RefreshToken { get; set; } = null!;

        public DateTime AccessTokenExpiry { get; set; }
    }
}
