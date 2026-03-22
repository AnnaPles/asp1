using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models
{
	public class User
	{
		public int Id { get; set; }

		[Required]
		[StringLength(50)]
		public string UserName { get; set; }

		[Required]
		[EmailAddress]
		[StringLength(100)]
		public string Email { get; set; }

		[Required]
		public string PasswordHash { get; set; }

		public ICollection<Post> Posts { get; set; } = new List<Post>();
		public ICollection<Comment> Comments { get; set; } = new List<Comment>();
		public ICollection<Subscription> Followers { get; set; } = new List<Subscription>();
		public ICollection<Subscription> Following { get; set; } = new List<Subscription>();
	}
}
