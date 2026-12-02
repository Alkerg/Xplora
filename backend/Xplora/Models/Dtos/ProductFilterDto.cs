using System.ComponentModel.DataAnnotations;

namespace Xplora.Models.Dtos
{
    public class ProductFilterDto
    {
        public List<int>? CategoryIds { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio mínimo no puede ser negativo")]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio máximo no puede ser negativo")]
        public decimal? MaxPrice { get; set; }
    }
}
