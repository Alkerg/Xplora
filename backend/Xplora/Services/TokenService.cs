using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xplora.Models;

namespace Xplora.Services
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(User user);
    }

    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;
        private readonly JsonWebTokenHandler _handler = new();

        public TokenService(JwtSettings settings)
        {
            _settings = settings;
        }

        public (string Token, DateTime ExpiresAt) CreateToken(User user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _settings.Issuer,
                Expires = expiresAt,
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                    [JwtRegisteredClaimNames.Email] = user.Email,
                    ["role"] = user.Role,
                    [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
                },
                SigningCredentials = new SigningCredentials(_settings.GetSigningKey(), SecurityAlgorithms.HmacSha256)
            };

            return (_handler.CreateToken(descriptor), expiresAt);
        }
    }
}
