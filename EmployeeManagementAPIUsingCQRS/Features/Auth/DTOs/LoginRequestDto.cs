namespace EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs
{
    public class LoginRequestDto
    {
        public string Username { get; set; } = null!;

        public string password { get; set; } = null!;
    }
}
