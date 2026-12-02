using Xplora.Models;
using Xplora.Models.Dtos;

namespace Xplora.Repository.IRepository
{
    public interface IBrandRepository
    {
        Task<ICollection<Brand>> GetBrands();
        Task<Brand> GetBrandById(int id);
        Task<int> CreateBrand(CreateBrandDto brand);
        Task<bool> UpdateBrand(Brand brand);
        Task<bool> DeleteBrand(int id);
    }
}
