using Xplora.Models;
using Xplora.Models.Dtos;

namespace Xplora.Repository.IRepository
{
    public interface ICategoryRepository
    {
        Task<ICollection<Category>> GetCategories();
        Task<Category> GetCategoryById(int id);
        Task<int> CreateCategory(CreateCategoryDto category);
        Task<bool> UpdateCategory(Category category);
        Task<bool> DeleteCategory(int id);
    }
}
