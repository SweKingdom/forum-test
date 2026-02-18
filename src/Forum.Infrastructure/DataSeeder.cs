using Forum.Domain.Entities;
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
            if (!await context.Categories.AnyAsync())
            {
                // Resolve the seeded users so their IDs can be used as FK values on threads,
                // posts, and comments. These queries run AFTER the user seeding block above,
                // so all three accounts are guaranteed to exist at this point.
                var users = await userManager.Users.ToListAsync();
                var admin = users.First(u => u.UserName == "admin");
                var testUser = users.First(u => u.UserName == "testuser");
                var john = users.First(u => u.UserName == "johndoe");

                // -----------------------------------------------------------------
                // Seed categories — the top-level groupings of forum discussions
                // -----------------------------------------------------------------
                var categories = new List<Category>
                {
                    new() { Name = "Ekonomi", Description = "Diskussioner om ekonomi, investeringar och finans" },
                    new() { Name = "Politik", Description = "Politiska debatter och samhallsfragor" },
                    new() { Name = "Hobby", Description = "Fritidsintressen, hantverk och hobbyprojekt" },
                    new() { Name = "Sport", Description = "Allt om sport, traning och halsa" }
                };
                context.Categories.AddRange(categories);
              
                await context.SaveChangesAsync();

                // Assign named variables for readability when constructing threads.
                var ekonomi = categories[0];
                var politik = categories[1];
                var hobby = categories[2];
                var sport = categories[3];

                // -----------------------------------------------------------------
                // Seed discussion threads — one per topic, spread across the four categories.
                // CreatedAt is back-dated using AddDays(-N) so the threads appear to have a
                // realistic history rather than all being created at the same instant.
                // -----------------------------------------------------------------

                // Two threads in the Ekonomi category.
                var thread1 = new DiscussionThread
                {
                    Title = "Basta sparformerna 2026?",       
                    Status = Status.Open,
                    CategoryId = ekonomi.CategoryId,
                    UserId = testUser.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                };
                var thread2 = new DiscussionThread
                {
                    Title = "Tankar om bostadsmarknaden",        
                    Status = Status.Open,
                    CategoryId = ekonomi.CategoryId,
                    UserId = john.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                };

                // One thread in the Politik category, started by admin.
                var thread3 = new DiscussionThread
                {
                    Title = "Valet 2026 - vad tror ni?",         
                    Status = Status.Open,
                    CategoryId = politik.CategoryId,
                    UserId = admin.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                };

                // One thread in the Hobby category about programming.
                var thread4 = new DiscussionThread
                {
                    Title = "Tips for nybbrjare i programmering", 
                    Status = Status.Open,
                    CategoryId = hobby.CategoryId,
                    UserId = testUser.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                };

                // Two threads in the Sport category: one open, one closed.
                var thread5 = new DiscussionThread
                {
                    Title = "Traning hemma - basta ovningarna",  
                    Status = Status.Open,
                    CategoryId = sport.CategoryId,
                    UserId = john.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                };
                var thread6 = new DiscussionThread
                {
                    // A closed thread demonstrates that the Status field is used in the schema.
                    Title = "Allsvenskan 2026 forutsagelser",  
                    Status = Status.Closed,
                    CategoryId = sport.CategoryId,
                    UserId = admin.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                };

                context.DiscussionThreads.AddRange(thread1, thread2, thread3, thread4, thread5, thread6);
                // SaveChangesAsync assigns ThreadId values before posts reference them.
                await context.SaveChangesAsync();

                // -----------------------------------------------------------------
                // Seed posts — the individual messages inside each thread.
                // Indexed in a list so that comments below can reference them by position.
                // -----------------------------------------------------------------
                var posts = new List<Post>
                {
                 
                    new() { Content = "Vad tycker ni ar det basta sattet att spara pengar idag? Aktier, fonder eller sparkonto?", ThreadId = thread1.ThreadId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-5) },
                    new() { Content = "Jag foredrar indexfonder, laga avgifter och bra avkastning over tid.", ThreadId = thread1.ThreadId, UserId = john.Id, CreatedAt = DateTime.UtcNow.AddDays(-4) },
                    new() { Content = "Bostadspriserna har gatt ner de senaste manaderna. Ar det lage att kopa nu?", ThreadId = thread2.ThreadId, UserId = john.Id, CreatedAt = DateTime.UtcNow.AddDays(-3) },
                    new() { Content = "Jag tror vi far se stora forandringar i aret. Vad tror ni?", ThreadId = thread3.ThreadId, UserId = admin.Id, CreatedAt = DateTime.UtcNow.AddDays(-4) },
                    new() { Content = "Nagon som har tips pa bra resurser for att lara sig C#?", ThreadId = thread4.ThreadId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-2) },
                    new() { Content = "Microsoft Learn ar gratis och riktigt bra!", ThreadId = thread4.ThreadId, UserId = admin.Id, CreatedAt = DateTime.UtcNow.AddDays(-1) },
                    new() { Content = "Vad ar era favorit hemmaovningar? Jag korsar mest marklyft och knaboj.", ThreadId = thread5.ThreadId, UserId = john.Id, CreatedAt = DateTime.UtcNow.AddDays(-1) },
                    new() { Content = "Vilka lag tror ni tar medalj i ar?", ThreadId = thread6.ThreadId, UserId = admin.Id, CreatedAt = DateTime.UtcNow.AddDays(-10) },
                };
                context.Posts.AddRange(posts);
                // SaveChangesAsync assigns PostId values before comments reference them.
                await context.SaveChangesAsync();
                // -----------------------------------------------------------------
                // Seed top-level comments on specific posts.
                // ParentCommentId is null for these — they are direct replies to a post,
                // not replies to another comment.
                // -----------------------------------------------------------------
                var comments = new List<Comment>
                {
                    // comments[0] — testUser agrees with john's indexfond recommendation (posts[1])
                    new() { Content = "Haller med! Indexfonder ar toppen.", PostId = posts[1].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-3) },
                    // comments[1] — testUser thanks admin for the Microsoft Learn tip (posts[5])
                    new() { Content = "Bra tips! Jag ska kolla pa det.", PostId = posts[5].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddHours(-12) },
                    // comments[2] — testUser says push-ups are underrated on john's workout post (posts[6])
                    new() { Content = "Armhavningar ar underrattade!", PostId = posts[6].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddHours(-6) },
                };
                context.Comments.AddRange(comments);
                // SaveChangesAsync assigns CommentId values before the nested reply references comments[2].
                await context.SaveChangesAsync();

                // -----------------------------------------------------------------
                // Seed a nested reply — a comment that replies to comments[2].
                // ParentCommentId links it to the parent comment, forming a threaded reply chain.
                // This demonstrates the self-referencing Comment relationship configured in
                // ForumDbContext.OnModelCreating (HasMany(Replies).WithOne(ParentComment)).
                // -----------------------------------------------------------------
                var reply = new Comment
                {
                    Content = "Absolut, speciellt med bred och smal variant!", // "Absolutely, especially wide and narrow grip!"
                    PostId = posts[6].PostId,              // Still attached to the same post as the parent comment
                    UserId = john.Id,                      // john replies to testUser's comment
                    ParentCommentId = comments[2].CommentId, // Links to testUser's "push-ups" comment
                    CreatedAt = DateTime.UtcNow.AddHours(-3)
                };
                context.Comments.Add(reply);
                await context.SaveChangesAsync();
            }


            }
    }
}
