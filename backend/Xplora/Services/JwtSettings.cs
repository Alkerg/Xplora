using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Xplora.Services
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";
        public string Issuer { get; set; } = "Xplora";
        public string Key { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; } = 60;
        public SymmetricSecurityKey GetSigningKey() => new(Encoding.UTF8.GetBytes(Key));
    }
}
