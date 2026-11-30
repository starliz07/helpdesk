using HelpDesk.Core.Models;
using HelpDesk.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using HelpDesk.Core.Interfaces;

namespace HelpDesk.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public EmployeeRepository(ISqlConnectionFactory factory) => _factory = factory;

        public async Task<Employee?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<Employee>(
                "SELECT * FROM employees WHERE id = @Id AND is_deleted = FALSE",
                new { Id = id });
        }

        public async Task SoftDeleteAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                "UPDATE employees SET is_deleted = TRUE WHERE id = @Id",
                new { Id = id });
        }

        public async Task<IReadOnlyList<Employee>> GetActiveAsync()
        {
            using var conn = _factory.CreateConnection();
            var list = await conn.QueryAsync<Employee>(
                "SELECT * FROM employees WHERE is_deleted = FALSE ORDER BY id");
            return list.AsList();
        }
    }
}
