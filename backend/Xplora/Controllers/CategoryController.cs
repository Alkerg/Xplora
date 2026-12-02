using Microsoft.AspNetCore.Mvc;
using Xplora.Models.Dtos;
using Xplora.Repository;
using Xplora.Repository.IRepository;

namespace Xplora.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet(Name = "GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepository.GetCategories();
            return Ok(categories);
        }

        [HttpGet("{id:int}", Name = "GetCategoryById")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category == null)
            {
                return NotFound("La categoría no fue encontrada");
            }
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto categoryDto)
        {
            
            var newId = await _categoryRepository.CreateCategory(categoryDto);
            if (newId <= 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al crear la categoría");
            }
            var categoryCreated = await _categoryRepository.GetCategoryById(newId);
            return Ok(categoryCreated);
        }
    }
}
