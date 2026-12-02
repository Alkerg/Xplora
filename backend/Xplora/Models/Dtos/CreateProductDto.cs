using System.ComponentModel.DataAnnotations;

namespace Xplora.Models.Dtos
{
    public class CreateProductDto
    {
        [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
        [StringLength(1000)] public string Description { get; set; } = string.Empty;
        [Url] public string? ImageUrl { get; set; }
        [Range(0.01, 99999.99)] public decimal Price { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }
        [Range(1, int.MaxValue)] public int CategoryId { get; set; }
        public int? BrandId { get; set; }
    }
}
