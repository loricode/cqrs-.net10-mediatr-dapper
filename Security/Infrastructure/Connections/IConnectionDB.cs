using System.Data;

namespace Infrastructure.Persistence.Connections
{
    public interface IConnectionDB
    {
        IDbConnection GetConnection();

    }
}