using System.Data;
using Backend.Models;
using Backend.Services;
using Dapper;
namespace Backend.Repository;

public class EmployeeRepository
{
    private readonly IDbConnection _dbConnection;
    private readonly ILogger<EmployeeRepository> _logger;

    public EmployeeRepository(DbConnection db, ILogger<EmployeeRepository> logger)
    {
        _dbConnection = db.CreateConnection();
        _logger = logger;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        const string sql = "SELECT * FROM Employees";
        return await _dbConnection.QueryAsync<Employee>(sql);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Employees WHERE EmployeeID = @Id";
        return await _dbConnection.QueryFirstOrDefaultAsync<Employee>(sql, new { Id = id });
    }

    public async Task<bool> CreateEmployee(Employee employee)
    {


        _logger.LogInformation("Attempting to create {employee}", employee);
        const string sql = @"
        INSERT INTO Employees (FirstName, LastName, Email) 
        VALUES (@FirstName, @LastName, @Email)";

        var success = await _dbConnection.ExecuteAsync(sql, employee);
        _logger.LogInformation("CreateEmployee: {success}", success);
        return success > 0;
    }


    public async Task EnsureCreatedAsync()
    {
        const string sql = @"IF NOT EXISTS (
    SELECT *
    FROM sys.tables
    WHERE name = 'Employees'
      AND schema_id = SCHEMA_ID('dbo')
)
BEGIN
    CREATE TABLE dbo.Employees (
        EmployeeID INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email VARCHAR(100) UNIQUE
    );
END";

        var result = await _dbConnection.ExecuteAsync(sql);
        _logger.LogInformation("EnsureCreatedAsync::{result}", result);
    }

    public async Task<int> ExecuteAsync(string sql)
    {
        return await _dbConnection.ExecuteAsync(sql);
    }

}
