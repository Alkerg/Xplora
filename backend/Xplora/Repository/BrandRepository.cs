using Dapper;
using System.Data;
using Xplora.Data;
using Xplora.Models;
using Xplora.Models.Dtos;
using Xplora.Repository.IRepository;

namespace Xplora.Repository
{
    public class BrandRepository: IBrandRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public BrandRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateBrand(CreateBrandDto brand)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", brand.Name, DbType.String);
                int newId = await conn.ExecuteScalarAsync<int>("CreateBrand", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<bool> DeleteBrand(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                int rows = await conn.ExecuteAsync("DeleteBrand", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }

        public async Task<ICollection<Brand>> GetBrands()
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                return (await conn.QueryAsync<Brand>("GetBrands", commandType: CommandType.StoredProcedure)).ToList();
            }
        }

        public async Task<Brand> GetBrandById(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                return await conn.QueryFirstOrDefaultAsync<Brand>("GetBrandById", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<bool> UpdateBrand(Brand brand)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", brand.Id, DbType.Int32);
                parameters.Add("@Name", brand.Name, DbType.String);
                int rows = await conn.ExecuteScalarAsync<int>("UpdateBrand", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }
    }
}
