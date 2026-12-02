using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Xplora.Models;
using Xplora.Models.Dtos;

namespace Xplora.Mappings
{
    public static class ProductMappings
    {
        public static Product ToProduct(this CreateProductDto productDto) => new Product
        {
            Name = productDto.Name.Trim(),
            Slug = GenerateSlug(productDto.Name),
            Description = productDto.Description.Trim(),
            ImageUrl = productDto.ImageUrl,
            Price = productDto.Price,
            Stock = productDto.Stock,
            CategoryId = productDto.CategoryId,
            BrandId = productDto.BrandId
            
        };
        
        
        private static string GenerateSlug(string text)
        {
            var normalized = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            var slug = Regex.Replace(sb.ToString(), "[^a-z0-9]+", "-").Trim('-');
            return slug;
        }


    }
}
