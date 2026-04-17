using EmployeeManagementAPIUsingCQRS.Models;
using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQuery : IRequest<Employee>
    {
        public int Id { get; set; }

        public GetEmployeeByIdQuery(int id)
        {
            Id = id;
        }
    }
}
