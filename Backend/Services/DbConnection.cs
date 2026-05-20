namespace Backend.Services;

using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

public class DbConnection(IConfiguration configuration)
{
    private readonly IConfiguration _configuration = configuration;

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        return new SqlConnection(connectionString);
    }
}
