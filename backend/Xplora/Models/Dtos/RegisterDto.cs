using System.ComponentModel.DataAnnotations;

namespace Xplora.Models.Dtos
{
    public class RegisterDto
    {
        [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
        [Required, StringLength(100, MinimumLength = 8)] public string Password { get; set; } = string.Empty;
        public string? Role { get; set; }
    }
}
