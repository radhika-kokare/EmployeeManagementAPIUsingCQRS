namespace EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs
{
    public class RegisterRequestDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
