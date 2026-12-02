using Dapper;
using Xplora.Data;
using Xplora.Models;
using Xplora.Repository.IRepository;
using System.Data;
using Xplora.Models.Dtos;

namespace Xplora.Repository
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public CategoryRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateCategory(CreateCategoryDto category)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", category.Name, DbType.String);
                int newId = await conn.ExecuteScalarAsync<int>("CreateCategory", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<bool> DeleteCategory(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                int rows = await conn.ExecuteAsync("DeleteCategory", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }

        public async Task<ICollection<Category>> GetCategories()
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                return (await conn.QueryAsync<Category>("GetCategories", commandType: CommandType.StoredProcedure)).ToList();
            }
        }

        public async Task<Category> GetCategoryById(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                return await conn.QueryFirstOrDefaultAsync<Category>("GetCategoryById", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<bool> UpdateCategory(Category category)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", category.Id, DbType.Int32);
                parameters.Add("@Name", category.Name, DbType.String);
                int rows = await conn.ExecuteScalarAsync<int>("UpdateCategory", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }
    }
}
