using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
	public class PostController : Controller
	{
		private readonly ApplicationDbContext _context;

		public PostController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index(int? tagId)
		{
			var query = _context.Posts
					.Include(p => p.Author)
					.Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
					.Include(p => p.Comments)
					.Where(p => !p.IsPrivate)
					.OrderByDescending(p => p.CreatedAt)
					.AsQueryable();

			if (tagId.HasValue)
			{
				query = query.Where(p => p.PostTags.Any(pt => pt.TagId == tagId.Value));
			}

			var model = await query.ToListAsync();
			ViewBag.Tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
			ViewBag.SelectedTagId = tagId;
			var currentUserId = User.Identity.IsAuthenticated ? GetCurrentUserId() : 0;
			ViewBag.FollowingIds = currentUserId == 0 ? new List<int>() : await _context.Subscriptions.Where(s => s.FollowerId == currentUserId).Select(s => s.FollowedId).ToListAsync();
			return View(model);
		}

		[Authorize]
		public async Task<IActionResult> Feed()
		{
			var userId = GetCurrentUserId();
			var subscriptions = await _context.Subscriptions
					.Where(s => s.FollowerId == userId)
					.Select(s => s.FollowedId)
					.ToListAsync();

			var posts = await _context.Posts
					.Include(p => p.Author)
					.Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
					.Where(p => subscriptions.Contains(p.AuthorId))
					.OrderByDescending(p => p.CreatedAt)
					.ToListAsync();

			return View(posts);
		}

		public async Task<IActionResult> Details(int id)
		{
			var post = await _context.Posts
					.Include(p => p.Author)
					.Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
					.Include(p => p.Comments).ThenInclude(c => c.Author)
					.FirstOrDefaultAsync(p => p.Id == id);

			if (post == null) return NotFound();
			if (post.IsPrivate && post.AuthorId != GetCurrentUserId())
				return Forbid();

			return View(post);
		}

		[Authorize]
		public IActionResult Create()
		{
			ViewBag.Tags = _context.Tags.OrderBy(t => t.Name).ToList();
			return View();
		}

		[Authorize]
		[HttpPost]
		public async Task<IActionResult> Create(CreatePostViewModel model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
				return View(model);
			}

			var post = new Post
			{
				Title = model.Title,
				Content = model.Content,
				IsPrivate = model.IsPrivate,
				CommentsEnabled = model.CommentsEnabled,
				AuthorId = GetCurrentUserId(),
				CreatedAt = DateTime.UtcNow
			};

			if (model.TagIds != null && model.TagIds.Any())
			{
				foreach (var tid in model.TagIds.Where(i => i > 0).Distinct())
					post.PostTags.Add(new PostTag { TagId = tid });
			}

			_context.Posts.Add(post);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}

		[Authorize]
		public async Task<IActionResult> Edit(int id)
		{
			var post = await _context.Posts
					.Include(p => p.PostTags)
					.FirstOrDefaultAsync(p => p.Id == id);
			if (post == null) return NotFound();
			if (post.AuthorId != GetCurrentUserId()) return Forbid();

			var model = new EditPostViewModel
			{
				Id = post.Id,
				Title = post.Title,
				Content = post.Content,
				IsPrivate = post.IsPrivate,
				CommentsEnabled = post.CommentsEnabled,
				TagIds = post.PostTags.Select(pt => pt.TagId).ToList()
			};

			ViewBag.Tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
			return View(model);
		}

		[Authorize]
		[HttpPost]
		public async Task<IActionResult> Edit(EditPostViewModel model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
				return View(model);
			}

			var post = await _context.Posts.Include(p => p.PostTags).FirstOrDefaultAsync(p => p.Id == model.Id);
			if (post == null) return NotFound();
			if (post.AuthorId != GetCurrentUserId()) return Forbid();

			post.Title = model.Title;
			post.Content = model.Content;
			post.IsPrivate = model.IsPrivate;
			post.CommentsEnabled = model.CommentsEnabled;

			post.PostTags.Clear();
			if (model.TagIds != null && model.TagIds.Any())
			{
				foreach (var tid in model.TagIds.Where(i => i > 0).Distinct())
					post.PostTags.Add(new PostTag { TagId = tid });
			}

			await _context.SaveChangesAsync();
			return RedirectToAction("Details", new { id = post.Id });
		}

		[Authorize]
		public async Task<IActionResult> Delete(int id)
		{
			var post = await _context.Posts.FindAsync(id);
			if (post == null) return NotFound();
			if (post.AuthorId != GetCurrentUserId()) return Forbid();

			_context.Posts.Remove(post);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}

		private int GetCurrentUserId()
		{
			return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
		}

		public class CreatePostViewModel
		{
			[Required]
			[StringLength(200)]
			public string Title { get; set; }

			[Required]
			public string Content { get; set; }

			public bool IsPrivate { get; set; }
			public bool CommentsEnabled { get; set; } = true;

			public List<int> TagIds { get; set; } = new();
		}

		public class EditPostViewModel : CreatePostViewModel
		{
			public int Id { get; set; }
		}
	}
}

