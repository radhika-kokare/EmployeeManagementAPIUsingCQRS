using EmployeeManagementAPIUsingCQRS.Data;
using EmployeeManagementAPIUsingCQRS.Models;
using MediatR;
using System.Data;
using Dapper;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, Employee>
    {
        private readonly DbConnectionFactory _connectionFactory;

        public GetEmployeeByIdQueryHandler(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Employee> Handle(
            GetEmployeeByIdQuery request,
            CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new
            {
                Id = request.Id
            };

            return await connection.QueryFirstOrDefaultAsync<Employee>(
                "sp_GetEmployeeById",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}