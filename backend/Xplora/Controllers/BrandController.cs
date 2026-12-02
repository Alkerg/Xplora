using Microsoft.AspNetCore.Mvc;
using Xplora.Data;
using Xplora.Models.Dtos;
using Xplora.Repository;
using Xplora.Repository.IRepository;

namespace Xplora.Controllers
{
    [ApiController]
    [Route("api/brands")]
    public class BrandController : ControllerBase
    {
        private readonly IBrandRepository _brandRepository;
        public BrandController(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        [HttpGet(Name = "GetBrands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _brandRepository.GetBrands();
            return Ok(brands);
        }

        [HttpGet("{id:int}", Name = "GetBrandById")]
        public async Task<IActionResult> GetBrandById(int id)
        {
            var brand = await _brandRepository.GetBrandById(id);
            if (brand == null)
            {
                return NotFound("La marca no fue encontrada");
            }
            return Ok(brand);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto brandDto)
        {

            var newId = await _brandRepository.CreateBrand(brandDto);
            if (newId <= 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al crear la marca");
            }
            var brandCreated = await _brandRepository.GetBrandById(newId);
            return Ok(brandCreated);
        }
    }
}
