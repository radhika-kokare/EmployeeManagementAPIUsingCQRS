using EmployeeManagementAPIUsingCQRS.Data;
using MediatR;
using System.Data;
using Dapper;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Update_Employee
{
    public class UpdateEmployeeCommandHandler
        : IRequestHandler<UpdateEmployeeCommand, bool>
    {
        private readonly DbConnectionFactory _connectionFactory;

        public UpdateEmployeeCommandHandler(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> Handle(
            UpdateEmployeeCommand request,
            CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new
            {
                request.Id,
                request.FirstName,
                request.LastName,
                request.Email,
                request.Department,
                request.Salary
            };

            var rowsAffected = await connection.ExecuteAsync(
                "sp_UpdateEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return rowsAffected > 0;
        }
    }
}