using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Xplora.Models;
using Xplora.Models.Dtos;
using Xplora.Repository.IRepository;
using Xplora.Services;

namespace Xplora.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly AuthCookie _authCookie;

        public AuthController(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ITokenService tokenService, AuthCookie authCookie)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _authCookie = authCookie;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var email = registerDto.Email.Trim().ToLowerInvariant();
            var role = string.IsNullOrWhiteSpace(registerDto.Role) ? "Usuario" : registerDto.Role;


            if (role == "Admin" && !User.IsInRole("Admin"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Solo un administrador puede registrar usuarios con rol Admin");
            }

            if(role != "Admin" && role != "Usuario")
            {
                return BadRequest("Rol invalido. Solo se permiten los roles 'Admin' o 'Usuario'");
            }

            if (await _userRepository.GetUserByEmail(email) != null)
            {
                return Conflict("Ya existe un usuario con ese correo");
            }

            var user = new User { Email = email, Role = role };
            user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

            var newId = await _userRepository.CreateUser(user);
            if (newId <= 0)
            {
                return BadRequest("Datos ingresados invalidos");
            }

            user.Id = newId;

            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok(new AuthResponseDto { Id = user.Id, Email = user.Email, Role = user.Role });
            }

            return Ok(SignIn(user));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {

            var user = await _userRepository.GetUserByEmail(loginDto.Email.Trim().ToLowerInvariant());

            if (user == null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password) == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Correo o contraseña incorrectos");
            }

            return Ok(SignIn(user));
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            _authCookie.Delete(Response);
            return NoContent();
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            int.TryParse(User.FindFirst("sub")?.Value, out var id);
            DateTime? expiresAt = long.TryParse(User.FindFirst("exp")?.Value, out var exp)
                ? DateTimeOffset.FromUnixTimeSeconds(exp).UtcDateTime
                : null;

            return Ok(new AuthResponseDto
            {
                Id = id,
                Email = User.FindFirst("email")?.Value ?? string.Empty,
                Role = User.FindFirst("role")?.Value ?? string.Empty,
                ExpiresAt = expiresAt
            });
        }

        private AuthResponseDto SignIn(User user)
        {
            var (token, expiresAt) = _tokenService.CreateToken(user);
            _authCookie.Append(Response, token);

            return new AuthResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                ExpiresAt = expiresAt
            };
        }
    }
}
