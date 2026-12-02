using Xplora.Models;
using Xplora.Models.Dtos;

namespace Xplora.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<ICollection<ProductDto>> GetProducts(ProductFilterDto filter);
        Task<Product?> GetProductById(int id);
        Task<int> CreateProduct(Product product);
        Task<bool> UpdateProduct(int id, Product product);
        Task<bool> DeleteProduct(int id);
        Task<ProductDto?> GetProductBySlug(string slug);

    }
}
