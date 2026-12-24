using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Cars.Data;

public class DatabaseConnectionFactory(IOptions<DbSettings> _dbSettings)
{
    readonly DbSettings _settings = _dbSettings.Value;

    public IDbConnection GetConnection()
    {
        var connection = new SqlConnection(_settings.DefaultConnection);
        connection.Open();
        return connection;
    }
}

