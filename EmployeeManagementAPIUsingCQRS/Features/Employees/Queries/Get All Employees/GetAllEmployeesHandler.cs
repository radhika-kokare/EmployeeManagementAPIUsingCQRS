using EmployeeManagementAPIUsingCQRS.Data;
using EmployeeManagementAPIUsingCQRS.Models;
using MediatR;
using System.Data;
using Dapper;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.Get_All_Employees
{
    public class GetAllEmployeesHandler : IRequestHandler<GetAllEmployeesQuery, IEnumerable<Employee>>
    {
        private readonly DbConnectionFactory _connectionFactory;

        public GetAllEmployeesHandler(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Employee>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryAsync<Employee>(
                "sp_GetAllEmployees",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
