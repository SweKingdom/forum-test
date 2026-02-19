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

          
            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "User" });

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Admin" });
           
            if (!await userManager.Users.AnyAsync())
            {
                
                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
                await userManager.AddToRoleAsync(admin, "User");

                var user1 = new ApplicationUser
                {
                    UserName = "testuser",
                    Email = "test@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };
                await userManager.CreateAsync(user1, "Test123!");
                await userManager.AddToRoleAsync(user1, "User");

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
        
                var users = await userManager.Users.ToListAsync();
                var admin = users.First(u => u.UserName == "admin");
                var testUser = users.First(u => u.UserName == "testuser");
                var john = users.First(u => u.UserName == "johndoe");

                var categories = new List<Category>
                {
                    new() { Name = "Ekonomi", Description = "Diskussioner om ekonomi, investeringar och finans" },
                    new() { Name = "Politik", Description = "Politiska debatter och samhallsfragor" },
                    new() { Name = "Hobby", Description = "Fritidsintressen, hantverk och hobbyprojekt" },
                    new() { Name = "Sport", Description = "Allt om sport, traning och halsa" }
                };
                context.Categories.AddRange(categories);
              
                await context.SaveChangesAsync();

                var ekonomi = categories[0];
                var politik = categories[1];
                var hobby = categories[2];
                var sport = categories[3];

       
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

                var thread3 = new DiscussionThread
                {
                    Title = "Valet 2026 - vad tror ni?",         
                    Status = Status.Open,
                    CategoryId = politik.CategoryId,
                    UserId = admin.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                };

                var thread4 = new DiscussionThread
                {
                    Title = "Tips for nybbrjare i programmering", 
                    Status = Status.Open,
                    CategoryId = hobby.CategoryId,
                    UserId = testUser.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                };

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
                    Title = "Allsvenskan 2026 forutsagelser",  
                    Status = Status.Closed,
                    CategoryId = sport.CategoryId,
                    UserId = admin.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                };

                context.DiscussionThreads.AddRange(thread1, thread2, thread3, thread4, thread5, thread6);
                await context.SaveChangesAsync();

            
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
                await context.SaveChangesAsync();

                var comments = new List<Comment>
                {
                    new() { Content = "Haller med! Indexfonder ar toppen.", PostId = posts[1].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddDays(-3) },
                    new() { Content = "Bra tips! Jag ska kolla pa det.", PostId = posts[5].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddHours(-12) },
                    new() { Content = "Armhavningar ar underrattade!", PostId = posts[6].PostId, UserId = testUser.Id, CreatedAt = DateTime.UtcNow.AddHours(-6) },
                };
                context.Comments.AddRange(comments);
                await context.SaveChangesAsync();

            
                var reply = new Comment
                {
                    Content = "Absolut, speciellt med bred och smal variant!", 
                    PostId = posts[6].PostId,            
                    UserId = john.Id,                  
                    ParentCommentId = comments[2].CommentId, 
                    CreatedAt = DateTime.UtcNow.AddHours(-3)
                };
                context.Comments.Add(reply);
                await context.SaveChangesAsync();
            }


            }
    }
}
