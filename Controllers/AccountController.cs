using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
	public class AccountController : Controller
	{
		private readonly ApplicationDbContext _context;

		public AccountController(ApplicationDbContext context)
		{
			_context = context;
		}

		public IActionResult Register() => View();

		[HttpPost]
		public async Task<IActionResult> Register(RegisterViewModel model)
		{
			if (!ModelState.IsValid)
				return View(model);

			if (await _context.Users.AnyAsync(u => u.UserName == model.UserName || u.Email == model.Email))
			{
				ModelState.AddModelError("", "Имя или Email уже используются");
				return View(model);
			}

			var user = new User
			{
				UserName = model.UserName,
				Email = model.Email,
				PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password)
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();

			await SignInUser(user);

			return RedirectToAction("Index", "Post");
		}

		public IActionResult Login() => View();

		[HttpPost]
		public async Task<IActionResult> Login(LoginViewModel model)
		{
			if (!ModelState.IsValid)
				return View(model);

			var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == model.UserName);
			if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
			{
				ModelState.AddModelError("", "Некорректные учётные данные");
				return View(model);
			}

			await SignInUser(user);
			return RedirectToAction("Index", "Post");
		}

		public async Task<IActionResult> Logout()
		{
			await HttpContext.SignOutAsync("BlogCookie");
			return RedirectToAction("Login");
		}

		public IActionResult AccessDenied() => View();

		private async Task SignInUser(User user)
		{
			var claims = new List<Claim>
						{
								new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
								new Claim(ClaimTypes.Name, user.UserName),
								new Claim(ClaimTypes.Email, user.Email)
						};

			var identity = new ClaimsIdentity(claims, "BlogCookie");
			var principal = new ClaimsPrincipal(identity);
			await HttpContext.SignInAsync("BlogCookie", principal);
		}

		public class RegisterViewModel
		{
			[Required]
			[Display(Name = "Имя пользователя")]
			public string UserName { get; set; }

			[Required]
			[EmailAddress]
			[Display(Name = "Email")]
			public string Email { get; set; }

			[Required]
			[DataType(DataType.Password)]
			[Display(Name = "Пароль")]
			public string Password { get; set; }

			[Required]
			[DataType(DataType.Password)]
			[Compare("Password")]
			[Display(Name = "Подтвердите пароль")]
			public string ConfirmPassword { get; set; }
		}

		public class LoginViewModel
		{
			[Required]
			[Display(Name = "Имя пользователя")]
			public string UserName { get; set; }

			[Required]
			[DataType(DataType.Password)]
			[Display(Name = "Пароль")]
			public string Password { get; set; }
		}
	}
}
