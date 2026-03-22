using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models
{
	public class Post
	{
		public int Id { get; set; }

		[Required]
		[StringLength(200)]
		public string Title { get; set; }

		[Required]
		public string Content { get; set; }

		public bool IsPrivate { get; set; }

		public bool CommentsEnabled { get; set; } = true;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public int AuthorId { get; set; }
		public User Author { get; set; }

		public ICollection<Comment> Comments { get; set; } = new List<Comment>();
		public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
	}
}
