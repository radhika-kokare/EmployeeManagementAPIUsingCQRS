using EmployeeManagementAPIUsingCQRS.Models;
using MediatR;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.Get_All_Employees
{
    public class GetAllEmployeesQuery : IRequest<IEnumerable<Employee>>
    {
    }
}
