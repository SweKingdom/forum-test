using Microsoft.EntityFrameworkCore;
using Forum.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Forum.Infrastructure
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the forum application.
    /// </summary>
    /// <remarks>The <see cref="ForumDbContext"/> provides access to forum-related entities, including users,
    /// discussion threads, posts, comments, and categories. It configures a SQLite database file named <c>forum.db</c>
    /// located in the application's base directory. This context should be used to query and persist forum data using
    /// standard Entity Framework Core patterns.</remarks>
    public class ForumDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<DiscussionThread> DiscussionThreads => Set<DiscussionThread>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dBpath = Path.Combine(AppContext.BaseDirectory, "forum.db");
            optionsBuilder.UseSqlite($"Filename = {dBpath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(u =>
            {
                u.HasKey(u => u.UserId);

                u.Property(u => u.UserName)
                        .IsRequired()
                        .HasMaxLength(150);

                u.Property(u => u.Email)
                        .IsRequired()
                        .HasMaxLength(200);

                u.Property(u => u.Password).IsRequired();

                u.HasIndex(u => u.Email).IsUnique();

                // u.HasMany(u => u.DiscussionThreads); // Överdefiniering
            });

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
                        .HasMaxLength(250);

                dt.HasOne(dt => dt.User)
                        .WithMany(u => u.DiscussionThreads)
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

                p.Property(p => p.Content).HasMaxLength(500);  // högre max length eller ingen alls?

                p.HasOne(p => p.User); // users behöver en lista med posts ?

                //p.HasOne(p => p.DiscussionThreads)
                //        .WithMany(dt => dt.Posts)
                //        .HasForeignKey(dt => dt.ThreadId); // ??                
                
                //p.HasMany(p => p.Comments); // Överdefiniering
            });

            modelBuilder.Entity<Comment>(co =>
            {
                co.HasKey(co => co.CommentId);

                co.Property(co => co.Content); // bör vara required och kanske en maxlength?

                co.HasOne(co => co.Post)
                        .WithMany(co => co.Comments)
                        .HasForeignKey(p => p.PostId); // ??

                co.HasMany(co => co.Replies)
                        .WithOne(co => co.ParentComment)
                        .HasForeignKey(co => co.ParentCommentId);
            });
        }
    }
}
