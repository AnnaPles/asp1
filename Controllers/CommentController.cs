using System.Security.Claims;
using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
	[Authorize]
	public class CommentController : Controller
	{
		private readonly ApplicationDbContext _context;

		public CommentController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(int postId, string content)
		{
			if (string.IsNullOrWhiteSpace(content))
				return RedirectToAction("Details", "Post", new { id = postId });

			var post = await _context.Posts.FindAsync(postId);
			if (post == null || !post.CommentsEnabled) return BadRequest("Комментирование недоступно");

			var comment = new Comment
			{
				PostId = postId,
				Content = content,
				AuthorId = GetCurrentUserId(),
				CreatedAt = DateTime.UtcNow
			};

			_context.Comments.Add(comment);
			await _context.SaveChangesAsync();

			return RedirectToAction("Details", "Post", new { id = postId });
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var comment = await _context.Comments.FindAsync(id);
			if (comment == null) return NotFound();
			if (comment.AuthorId != GetCurrentUserId()) return Forbid();

			_context.Comments.Remove(comment);
			await _context.SaveChangesAsync();

			return RedirectToAction("Details", "Post", new { id = comment.PostId });
		}

		private int GetCurrentUserId()
		{
			return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
		}
	}
}
