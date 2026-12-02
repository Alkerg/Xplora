using Microsoft.AspNetCore.Identity;
using Xplora.Models;
using Xplora.Repository.IRepository;

namespace Xplora.Data
{
    public static class Seeder
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

            await SeedUserAsync(app, userRepository, passwordHasher, "SeedAdmin", "Admin");
            await SeedUserAsync(app, userRepository, passwordHasher, "SeedUser", "Usuario");
        }

        private static async Task SeedUserAsync(WebApplication app, IUserRepository userRepository, IPasswordHasher<User> passwordHasher, string section, string role)
        {
            var logger = app.Logger;
            var email = app.Configuration[$"{section}:Email"]?.Trim().ToLowerInvariant();
            var password = app.Configuration[$"{section}:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("{Section}:Email o {Section}:Password no están configurados; no se crea el usuario inicial con rol {Role}", section, section, role);
                return;
            }

            try
            {
                var existing = await userRepository.GetUserByEmail(email);
                if (existing != null)
                {
                    if (existing.Role != role)
                        logger.LogWarning("El usuario {Email} ya existe con rol {Role}", email, existing.Role);
                    return;
                }

                var user = new User { Email = email, Role = role };
                user.PasswordHash = passwordHasher.HashPassword(user, password);

                var newId = await userRepository.CreateUser(user);
                if (newId > 0)
                    logger.LogInformation("Usuario inicial {Email} con rol {Role} creado", email, role);
                else
                    logger.LogWarning("No se pudo crear el usuario inicial {Email} con rol {Role}", email, role);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al crear el usuario inicial con rol {Role}", role);
            }
        }
    }
}
