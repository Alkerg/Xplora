using System.ComponentModel.DataAnnotations;

namespace Xplora.Models
{
    public class Brand
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    }
}
