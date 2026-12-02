using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using PaaPinden.Models;

namespace PaaPinden.Data
{
    public class PaaPindenContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<FeedPost> FeedPosts { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public PaaPindenContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<FeedPost>()
                .HasOne<ApplicationUser>(feedPost => feedPost.User)
                .WithMany(user => user.FeedPosts)
                .HasForeignKey(feedPost => feedPost.UserId);

            builder.Entity<ForumPost>()
                .HasOne<ApplicationUser>(forumPost => forumPost.User)
                .WithMany(user => user.ForumPosts)
                .HasForeignKey(forumPost => forumPost.UserId);

            builder.Entity<Follow>()
                .HasKey(follow => new { follow.UserId, follow.FollowedUserId });

            builder.Entity<Follow>()
                .HasOne<ApplicationUser>(follow => follow.User)
                .WithMany(user => user.Following)
                .HasForeignKey(follow => follow.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Follow>()
                .HasOne<ApplicationUser>(follow => follow.FollowedUser)
                .WithMany(user => user.Followers)
                .HasForeignKey(follow => follow.FollowedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>()
                .HasOne<ApplicationUser>(comment => comment.User)
                .WithMany(user => user.Comments)
                .HasForeignKey(comment => comment.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Entity<Comment>()
                .HasOne<FeedPost>(comment => comment.FeedPost)
                .WithMany(feedpost => feedpost.Comments)
                .HasForeignKey(comment => comment.FeedPostId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Entity<Comment>()
                .HasOne<ForumPost>(comment => comment.ForumPost)
                .WithMany(forumpost => forumpost.Comments)
                .HasForeignKey(comment => comment.ForumPostId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(builder);
        }

    }
}

