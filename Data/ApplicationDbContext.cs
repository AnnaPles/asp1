using Microsoft.EntityFrameworkCore;
using BlogApp.Models;

namespace BlogApp.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Post> Posts { get; set; }
		public DbSet<Comment> Comments { get; set; }
		public DbSet<Subscription> Subscriptions { get; set; }
		public DbSet<Tag> Tags { get; set; }
		public DbSet<PostTag> PostTags { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<User>()
					.HasIndex(u => u.UserName)
					.IsUnique();

			modelBuilder.Entity<User>()
					.HasIndex(u => u.Email)
					.IsUnique();

			modelBuilder.Entity<PostTag>()
					.HasKey(pt => new { pt.PostId, pt.TagId });

			modelBuilder.Entity<Subscription>()
					.HasIndex(s => new { s.FollowerId, s.FollowedId })
					.IsUnique();

			modelBuilder.Entity<Subscription>()
					.HasOne(s => s.Follower)
					.WithMany(u => u.Following)
					.HasForeignKey(s => s.FollowerId)
					.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Subscription>()
					.HasOne(s => s.Followed)
					.WithMany(u => u.Followers)
					.HasForeignKey(s => s.FollowedId)
					.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<PostTag>()
					.HasOne(pt => pt.Post)
					.WithMany(p => p.PostTags)
					.HasForeignKey(pt => pt.PostId);

			modelBuilder.Entity<PostTag>()
					.HasOne(pt => pt.Tag)
					.WithMany(t => t.PostTags)
					.HasForeignKey(pt => pt.TagId);
		}
	}
}
