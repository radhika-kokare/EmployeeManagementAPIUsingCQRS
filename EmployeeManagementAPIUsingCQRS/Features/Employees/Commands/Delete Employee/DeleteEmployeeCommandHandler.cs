using EmployeeManagementAPIUsingCQRS.Data;
using MediatR;
using System.Data;
using Dapper;

namespace EmployeeManagementAPIUsingCQRS.Features.Employees.Commands.Delete_Employee
{
    public class DeleteEmployeeCommandHandler
        : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DeleteEmployeeCommandHandler(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new
            {
                Id = request.Id
            };

            var rowsAffected = await connection.ExecuteAsync(
                "sp_DeleteEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return rowsAffected > 0;
        }
    }
}