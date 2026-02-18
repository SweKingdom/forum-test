using Forum.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Infrastructure
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;
    }
    public class ForumDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ForumDbContext(DbContextOptions<ForumDbContext> options) : base(options) { }

        public DbSet<DiscussionThread> DiscussionThreads => Set<DiscussionThread>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(c =>
            {
                c.HasKey(c => c.CategoryId);

                c.Property(c => c.Name)
                        .IsRequired()
                        .HasMaxLength(250);

                c.Property(c => c.Description);

                // c.HasMany(c => c.DiscussionThreads); // Överdefiniering
            });

            modelBuilder.Entity<DiscussionThread>(dt =>
            {
                dt.HasKey(dt => dt.ThreadId);

                dt.Property(dt => dt.Title)
                        .IsRequired()
                        .HasMaxLength(150);

                dt.HasOne<ApplicationUser>()
                        .WithMany()
                        .HasForeignKey(u => u.UserId);

                dt.HasOne(dt => dt.Category)
                        .WithMany(c => c.DiscussionThreads)
                        .HasForeignKey(c => c.CategoryId);

                dt.HasMany(dt => dt.Posts)
                        .WithOne(dt => dt.DiscussionThreads)
                        .HasForeignKey(p => p.PostId);
            });

            modelBuilder.Entity<Post>(p =>
            {
                p.HasKey(p => p.PostId);

                p.Property(p => p.Content).HasMaxLength(5000).IsRequired();  // högre max length eller ingen alls?

                p.HasOne<ApplicationUser>()
                     .WithMany()
                    .HasForeignKey(p => p.UserId); ; // users behöver en lista med posts ?

                //p.HasOne(p => p.DiscussionThreads)
                //        .WithMany(dt => dt.Posts)
                //        .HasForeignKey(dt => dt.ThreadId);                
                
                //p.HasMany(p => p.Comments); // Överdefiniering
            });

            modelBuilder.Entity<Comment>(co =>
            {
                co.HasKey(co => co.CommentId);

                co.Property(co => co.Content).IsRequired(); // bör vara required och kanske en maxlength?

                co.HasOne(co => co.Post)
                        .WithMany(co => co.Comments)
                        .HasForeignKey(p => p.PostId); // ??

                co.HasMany(co => co.Replies)
                        .WithOne(co => co.ParentComment)
                        .HasForeignKey(co => co.ParentCommentId);

                co.HasOne<ApplicationUser>()
                   .WithMany()
                   .HasForeignKey(co => co.UserId);
            });
        }
    }
}
