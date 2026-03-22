namespace BlogApp.Models
{
	public class Subscription
	{
		public int Id { get; set; }

		public int FollowerId { get; set; }
		public User Follower { get; set; }

		public int FollowedId { get; set; }
		public User Followed { get; set; }

		public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
	}
}
