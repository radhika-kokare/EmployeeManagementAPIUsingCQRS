using EmployeeManagementAPIUsingCQRS.Data;
using MediatR;
using System.Data;
using Dapper;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Create_Employee
{
    public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, int>
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CreateEmployeeHandler(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new
            {
                request.FirstName,
                request.LastName,
                request.Email,
                request.Department,
                request.Salary
            };

            return await connection.ExecuteScalarAsync<int>(
                "sp_CreateEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}