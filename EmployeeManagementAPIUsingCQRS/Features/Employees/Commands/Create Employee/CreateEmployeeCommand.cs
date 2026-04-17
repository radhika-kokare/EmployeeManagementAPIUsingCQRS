using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Create_Employee
{
    public class CreateEmployeeCommand : IRequest<int>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Department { get; set; }
        public decimal Salary { get; set; }
    }
}
