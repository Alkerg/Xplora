using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xplora.Mappings;
using Xplora.Models;
using Xplora.Models.Dtos;
using Xplora.Repository.IRepository;

namespace Xplora.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize(Roles = "Admin,Usuario")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet(Name="GetProducts")]
        public async Task<IActionResult> GetProducts([FromQuery] ProductFilterDto filter)
        {
            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return BadRequest("El precio minimo no puede ser mayor que el precio maximo");
            }

            var products = await _productRepository.GetProducts(filter);
            return Ok(products);
        }

        [HttpGet("{id:int}", Name="GetProductById")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound("El producto no fue encontrado");
            }
            return Ok(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(CreateProductDto productDto)
        {
            var product = productDto.ToProduct();
            var newId = await _productRepository.CreateProduct(product);
            if (newId < 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al crear el producto");
            }
            var productCreated = await _productRepository.GetProductById(newId);
            return Ok(productCreated);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, CreateProductDto productDto)
        {
            var product = await _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound("El ID del producto no existe");
            }

            var updated = await _productRepository.UpdateProduct(id, productDto.ToProduct());
            if (!updated)
            {
                return BadRequest("Error al actualizar el producto");
            }
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productRepository.DeleteProduct(id);
            if (!deleted)
            {
                return BadRequest("Error al eliminar el producto");
            }
            return NoContent();
        }


        [HttpGet("slug/{slug}", Name = "GetProductBySlug")]
        public async Task<IActionResult> GetProductBySlug(string slug)
        {
            var product = await _productRepository.GetProductBySlug(slug);
            if (product == null)
            {
                return NotFound("El producto no fue encontrado");
            }
            return Ok(product);
        }

    }
}
