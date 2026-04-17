using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Delete_Employee
{
    public class DeleteEmployeeCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteEmployeeCommand(int id)
        {
            Id = id;
        }
    }
}
