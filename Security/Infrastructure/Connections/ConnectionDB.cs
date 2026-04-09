using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Persistence.Connections
{
    public class ConnectionDB(IConfiguration configuration) : IConnectionDB
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        public IDbConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}