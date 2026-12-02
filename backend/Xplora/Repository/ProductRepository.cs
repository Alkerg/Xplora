using Dapper;
using Xplora.Data;
using Xplora.Models;
using Xplora.Repository.IRepository;
using System.Data;
using Xplora.Models.Dtos;

namespace Xplora.Repository
{
    public class ProductRepository : IProductRepository 
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProductRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateProduct(Product product)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", product.Name, DbType.String);
                parameters.Add("@Description", product.Description, DbType.String);
                parameters.Add("@ImageUrl", product.ImageUrl, DbType.String);
                parameters.Add("@Slug", product.Slug, DbType.String);
                parameters.Add("@Price", product.Price, DbType.Decimal);
                parameters.Add("@Stock", product.Stock, DbType.Int32);
                parameters.Add("@CategoryId", product.CategoryId, DbType.Int32);
                parameters.Add("@BrandId", product.BrandId, DbType.Int32);

                return await conn.ExecuteScalarAsync<int>("CreateProduct", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<bool> DeleteProduct(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);

                int rows = await conn.ExecuteScalarAsync<int>("DeleteProduct", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }

        public async Task<Product?> GetProductById(int id)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                return await conn.QueryFirstOrDefaultAsync<Product>("GetProductById", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ProductDto?> GetProductBySlug(string slug)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Slug", slug, DbType.String);
                return await conn.QueryFirstOrDefaultAsync<ProductDto>("GetProductBySlug", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ICollection<ProductDto>> GetProducts(ProductFilterDto filter)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                string? categoryIds = filter.CategoryIds is { Count: > 0 } ? string.Join(",", filter.CategoryIds.Distinct()): null;

                var parameters = new DynamicParameters();
                parameters.Add("@CategoryIds", categoryIds, DbType.String);
                parameters.Add("@MinPrice", filter.MinPrice, DbType.Decimal);
                parameters.Add("@MaxPrice", filter.MaxPrice, DbType.Decimal);

                var products = await conn.QueryAsync<ProductDto>("GetProducts", parameters, commandType: CommandType.StoredProcedure);
                return products.ToList();
            }
        }

        public async Task<bool> UpdateProduct(int id, Product product)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                parameters.Add("@Name", product.Name, DbType.String);
                parameters.Add("@Slug", product.Slug, DbType.String);
                parameters.Add("@Description", product.Description, DbType.String);
                parameters.Add("@ImageUrl", product.ImageUrl, DbType.String);
                parameters.Add("@Price", product.Price, DbType.Decimal);
                parameters.Add("@Stock", product.Stock, DbType.Int32);
                parameters.Add("@CategoryId", product.CategoryId, DbType.Int32);
                parameters.Add("@BrandId", product.BrandId, DbType.Int32);

                int rows = await conn.ExecuteScalarAsync<int>("UpdateProduct", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }
    }
}
