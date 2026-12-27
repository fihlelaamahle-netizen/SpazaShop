using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Data;
using SpazaShop.Models;

namespace SpazaShop.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
	private readonly ApplicationDbContext _db;
	private readonly IWebHostEnvironment _env;
	public AdminController(ApplicationDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

	public async Task<IActionResult> Index() =>
		View(await _db.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync());

	public async Task<IActionResult> Orders() =>
		View(await _db.Orders.Include(o => o.Items).OrderByDescending(o => o.Id).ToListAsync());

	public async Task<IActionResult> Edit(int id = 0)
	{
		var product = id == 0 ? new Product { CategoryId = 1 } : await _db.Products.FindAsync(id);
		if (product == null) return NotFound();
		ViewBag.Categories = await _db.Categories.ToListAsync();
		return View(product);
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(Product input, IFormFile? picture)
	{
		ModelState.Remove(nameof(Product.ImageUrl));
		var ext = Path.GetExtension(picture?.FileName ?? "").ToLowerInvariant();

		if (input.Price <= 0 || input.Stock < 0)
			ModelState.AddModelError("", "Price must be above 0 and stock can't be negative.");
		if (picture != null && (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext) || picture.Length > 2_000_000))
			ModelState.AddModelError("", "Use a JPG, PNG or WEBP picture under 2 MB.");

		var product = input.Id == 0 ? new Product() : await _db.Products.FindAsync(input.Id);
		if (product == null) return NotFound();

		if (!ModelState.IsValid)
		{
			ViewBag.Categories = await _db.Categories.ToListAsync();
			return View(input);
		}

		product.Name = input.Name;
		product.Price = input.Price;
		product.Stock = input.Stock;
		product.CategoryId = input.CategoryId;

		if (picture != null)
		{
			var file = $"{Guid.NewGuid()}{ext}";
			using var stream = System.IO.File.Create(Path.Combine(_env.WebRootPath, "images", file));
			await picture.CopyToAsync(stream);
			product.ImageUrl = $"/images/{file}";
		}

		if (input.Id == 0) _db.Products.Add(product);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(int id)
	{
		var product = await _db.Products.FindAsync(id);
		if (product != null)
		{
			_db.Products.Remove(product);
			await _db.SaveChangesAsync();
		}
		return RedirectToAction(nameof(Index));
	}
}