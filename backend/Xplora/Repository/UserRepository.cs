using Dapper;
using System.Data;
using Xplora.Data;
using Xplora.Models;
using Xplora.Repository.IRepository;

namespace Xplora.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Email", email, DbType.String);
                return await conn.QueryFirstOrDefaultAsync<User>("GetUserByEmail", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> CreateUser(User user)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Email", user.Email, DbType.String);
                parameters.Add("@PasswordHash", user.PasswordHash, DbType.String);
                parameters.Add("@Role", user.Role, DbType.String);
                return await conn.ExecuteScalarAsync<int>("CreateUser", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
