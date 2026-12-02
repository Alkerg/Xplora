using System.ComponentModel.DataAnnotations;

namespace Xplora.Models.Dtos
{
    public class CreateCategoryDto
    {
        [StringLength(100)] public string Name { get; set; } = string.Empty;
    }
}
