using EquipmentRental.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace EquipmentRental.Data.Persistence
{
    /// <summary>
    /// Seeds the database with required roles and a default admin account on startup.
    /// Call SeedAsync from Program.cs inside a scoped service block.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            RoleManager<IdentityRole<Guid>> roleManager,
            UserManager<User> userManager)
        {
            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager);
        }

        /// <summary>
        /// Creates the Admin and User roles if they do not already exist.
        /// </summary>
        private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }

        /// <summary>
        /// Creates a default admin account if one does not already exist.
        /// Credentials are read from environment variables so they are never
        /// stored in source code:
        ///   ADMIN_USERNAME  (default: admin)
        ///   ADMIN_EMAIL     (default: admin@equipmentrental.com)
        ///   ADMIN_PASSWORD  (default: Admin123!)
        /// </summary>
        private static async Task SeedAdminAsync(UserManager<User> userManager)
        {
            var username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")
                           ?? "admin";
            var email = Environment.GetEnvironmentVariable("ADMIN_EMAIL")
                        ?? "admin@equipmentrental.com";
            var password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
                           ?? "Admin123!";

            if (await userManager.FindByNameAsync(username) != null)
            {
                // Admin already exists — nothing to do
                return;
            }

            var admin = new User
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
