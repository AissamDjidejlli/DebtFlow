
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DeptFlow.DAL.Database;

public class DBConnectionFactory
{
    private readonly string _connectionString;

    public DBConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(
            "DebtFlowConnectionString")!;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
