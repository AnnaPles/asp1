using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
	[Authorize]
	public class TagController : Controller
	{
		private readonly ApplicationDbContext _context;

		public TagController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
			return View(tags);
		}

		public IActionResult Create() => View();

		[HttpPost]
		public async Task<IActionResult> Create(Tag model)
		{
			if (!ModelState.IsValid) return View(model);

			if (await _context.Tags.AnyAsync(t => t.Name == model.Name))
			{
				ModelState.AddModelError("", "Тег уже существует");
				return View(model);
			}

			_context.Tags.Add(model);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}

		public async Task<IActionResult> Edit(int id)
		{
			var tag = await _context.Tags.FindAsync(id);
			if (tag == null) return NotFound();
			return View(tag);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(Tag model)
		{
			if (!ModelState.IsValid) return View(model);

			var tag = await _context.Tags.FindAsync(model.Id);
			if (tag == null) return NotFound();

			tag.Name = model.Name;
			await _context.SaveChangesAsync();

			return RedirectToAction("Index");
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var tag = await _context.Tags.FindAsync(id);
			if (tag == null) return NotFound();

			_context.Tags.Remove(tag);
			await _context.SaveChangesAsync();

			return RedirectToAction("Index");
		}
	}
}
