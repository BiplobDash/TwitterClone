using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistance;

namespace TwitterClone.Api.Data
{
    // Makes the database match the "SuperAdmin" configuration.
    // Runs on every start, so running it twice must change nothing (idempotent).
    public static class SuperAdminSeeder
    {
        public static void Seed(IServiceProvider services, SuperAdminSettings? settings)
        {
            using var scope = services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SuperAdminSeeder));

            if (settings is null || string.IsNullOrWhiteSpace(settings.Email))
            {
                logger.LogWarning("No SuperAdmin:Email is configured. Skipping the super admin seed.");
                return;
            }

            var context = scope.ServiceProvider.GetRequiredService<TwitterCloneDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            var superAdminRole = context.Roles.Single(r => r.Name == RoleNames.SuperAdmin);
            var userRole = context.Roles.Single(r => r.Name == RoleNames.User);
            var email = settings.Email.Trim();

            // 1. Configuration is the only source of super admins: demote everyone else.
            var demoted = context.UserRoles
                .Where(ur => ur.RoleId == superAdminRole.Id && ur.User.Email != email)
                .ToList();
            context.UserRoles.RemoveRange(demoted);

            // 2. Find the account, or create it.
            var user = context.Users
                .Include(u => u.UserRoles)
                .SingleOrDefault(u => u.Email == email);

            if (user is null)
            {
                if (string.IsNullOrWhiteSpace(settings.Password))
                {
                    logger.LogError("Set SuperAdmin:Password to create the super admin account {Email}.", email);
                    context.SaveChanges(); // still save the demotions
                    return;
                }

                user = new User
                {
                    FirstName = settings.FirstName.Trim(),
                    LastName = settings.LastName.Trim(),
                    Email = email,
                    Username = settings.Username.Trim(),
                };
                user.PasswordHash = passwordHasher.Hash(user.ToDto(), settings.Password);
                user.UserRoles.Add(new UserRole(Guid.NewGuid()) { RoleId = userRole.Id });

                context.Users.Add(user);
            }

            // 3. Make sure the account has the role.
            if (!user.UserRoles.Any(ur => ur.RoleId == superAdminRole.Id))
            {
                user.UserRoles.Add(new UserRole(Guid.NewGuid()) { RoleId = superAdminRole.Id });
            }

            context.SaveChanges();
            logger.LogInformation("The super admin is {Email}.", email);
        }
    }
}
