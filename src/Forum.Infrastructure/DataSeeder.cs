using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Infrastructure
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ForumDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

           
            await context.Database.MigrateAsync();

            // Seed roles
            // Two roles exist in this forum: "User" (regular member) and "Admin" (moderator).
            // RoleExistsAsync checks by name, so this block is idempotent — roles are only
            // created once even if SeedAsync is called on every restart.
            // ---------------------------------------------------------------------------------
            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "User" });

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Admin" });
            // Seed demo users
            // Guarded by AnyAsync — if the AspNetUsers table already contains rows, the entire
            // user seeding block is skipped. This means all three demo accounts are seeded
            // together or not at all.
            //
            // UserManager.CreateAsync handles password hashing, security stamp generation,
            // and all other Identity-managed fields. Never set PasswordHash directly on
            // ApplicationUser when using Identity — always go through UserManager.
            //
            // Demo credentials (safe only for development):
            //   admin    / Admin123!  — has both Admin and User roles
            //   testuser / Test123!   — has User role only
            //   johndoe  / John123!   — has User role only
            // ---------------------------------------------------------------------------------
            if (!await userManager.Users.AnyAsync())
            {
                // Create the admin account — the only user with the Admin role.
                // Admins can perform moderation actions (e.g. close threads, delete posts).
                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };
                await userManager.CreateAsync(admin, "Admin123!");
                // Admin is given both roles so they can also perform regular user actions.
                await userManager.AddToRoleAsync(admin, "Admin");
                await userManager.AddToRoleAsync(admin, "User");

                // Create the first regular test user account.
                var user1 = new ApplicationUser
                {
                    UserName = "testuser",
                    Email = "test@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };
                await userManager.CreateAsync(user1, "Test123!");
                await userManager.AddToRoleAsync(user1, "User");

                // Create the second regular test user account, providing variety in forum content.
                var user2 = new ApplicationUser
                {
                    UserName = "johndoe",
                    Email = "john@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };
                await userManager.CreateAsync(user2, "John123!");
                await userManager.AddToRoleAsync(user2, "User");
            }

        }
    }
}
