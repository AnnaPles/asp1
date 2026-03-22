using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models
{
	public class Tag
	{
		public int Id { get; set; }

		[Required]
		[StringLength(50)]
		public string Name { get; set; }

		public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
	}
}
