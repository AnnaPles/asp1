using System.Security.Claims;
using BlogApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
	[Authorize]
	public class SubscriptionController : Controller
	{
		private readonly ApplicationDbContext _context;

		public SubscriptionController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var userId = GetCurrentUserId();
			var following = await _context.Subscriptions
					.Include(s => s.Followed)
					.Where(s => s.FollowerId == userId)
					.ToListAsync();

			var followers = await _context.Subscriptions
					.Include(s => s.Follower)
					.Where(s => s.FollowedId == userId)
					.ToListAsync();

			ViewBag.Following = following;
			ViewBag.Followers = followers;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Follow(int followedId)
		{
			var userId = GetCurrentUserId();
			if (userId == followedId) return BadRequest("Нельзя подписаться на себя");

			if (await _context.Subscriptions.AnyAsync(s => s.FollowerId == userId && s.FollowedId == followedId))
				return RedirectToAction("Index", "Post");

			_context.Subscriptions.Add(new Models.Subscription
			{
				FollowerId = userId,
				FollowedId = followedId,
				SubscribedAt = DateTime.UtcNow
			});

			await _context.SaveChangesAsync();
			return RedirectToAction("Index", "Post");
		}

		[HttpPost]
		public async Task<IActionResult> Unfollow(int followedId)
		{
			var userId = GetCurrentUserId();
			var subscription = await _context.Subscriptions
					.FirstOrDefaultAsync(s => s.FollowerId == userId && s.FollowedId == followedId);

			if (subscription != null)
			{
				_context.Subscriptions.Remove(subscription);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction("Index", "Post");
		}

		private int GetCurrentUserId()
		{
			return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
		}
	}
}
