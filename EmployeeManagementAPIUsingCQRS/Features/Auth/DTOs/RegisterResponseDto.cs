namespace EmployeeManagementAPIUsingCQRS.Features.Auth.DTOs
{
    public class RegisterResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = null!;
    }
}
