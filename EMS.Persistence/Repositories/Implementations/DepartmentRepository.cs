using Dapper;
using EMS.Domain.Entities;
using EMS.Persistence.Context;
using EMS.Application.Interfaces;

namespace EMS.Persistence.Repositories.Implementations;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DapperContext _context;

    public DepartmentRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        var sql = "SELECT * FROM Departments WHERE IsDeleted = 0";

        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<Department>(sql);
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        var sql = @"SELECT * FROM Departments
                    WHERE DepartmentId=@Id
                    AND IsDeleted=0";

        using var connection = _context.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Department>(sql,
            new { Id = id });
    }

    public async Task<int> CreateAsync(Department department)
    {
        var sql = @"
INSERT INTO Departments
(
DepartmentCode,
DepartmentName,
Description,
IsActive,
CreatedOn,
CreatedBy,
IsDeleted
)
VALUES
(
@DepartmentCode,
@DepartmentName,
@Description,
1,
GETDATE(),
'Admin',
0
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(sql, department);
    }
}