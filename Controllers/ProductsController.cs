using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Data;

namespace SpazaShop.Controllers;

public class ProductsController : Controller
{
	private readonly ApplicationDbContext _db;
	public ProductsController(ApplicationDbContext db) => _db = db;

	public async Task<IActionResult> Index(string? q, int? categoryId)
	{
		var products = _db.Products.Include(p => p.Category).AsQueryable();

		if (!string.IsNullOrWhiteSpace(q))
			products = products.Where(p => EF.Functions.Like(p.Name, $"%{q}%"));

		if (categoryId != null)
			products = products.Where(p => p.CategoryId == categoryId);

		return View(await products.OrderBy(p => p.Name).ToListAsync());
	}

	public async Task<IActionResult> Details(int id)
	{
		var product = await _db.Products.Include(p => p.Category)
			.FirstOrDefaultAsync(p => p.Id == id);
		if (product == null) return NotFound();

		ViewBag.Related = await _db.Products
			.Where(p => p.CategoryId == product.CategoryId && p.Id != id)
			.ToListAsync();

		return View(product);
	}
}
