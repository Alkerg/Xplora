using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace Xplora.Data
{
    public interface IDbConnectionFactory
    {
        DbConnection GetConnection();
    }

    public class SqlConnectionFactory: IDbConnectionFactory
    {
        private readonly string _connectionString;
        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }
        
        public DbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
                    
                
    }
}
