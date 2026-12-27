using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Data;
using SpazaShop.Models;

namespace SpazaShop.Controllers;

public class CartController : Controller
{
	private readonly ApplicationDbContext _db;
	public CartController(ApplicationDbContext db) => _db = db;

	public async Task<IActionResult> Index()
	{
		var cart = HttpContext.Session.GetCart();
		var products = await _db.Products.Where(p => cart.Keys.Contains(p.Id)).ToListAsync();
		ViewBag.Cart = cart;
		return View(products);
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Add(int id, int quantity = 1)
	{
		var product = await _db.Products.FindAsync(id);
		if (product == null || product.Stock == 0) return RedirectToAction(nameof(Index));

		var cart = HttpContext.Session.GetCart();
		cart[id] = Math.Clamp(cart.GetValueOrDefault(id) + quantity, 1, product.Stock);
		HttpContext.Session.SaveCart(cart);
		return RedirectToAction(nameof(Index));
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Update(int id, int quantity)
	{
		var cart = HttpContext.Session.GetCart();
		var product = await _db.Products.FindAsync(id);

		if (product == null || product.Stock == 0 || quantity <= 0) cart.Remove(id);
		else cart[id] = Math.Min(quantity, product.Stock);

		HttpContext.Session.SaveCart(cart);
		return RedirectToAction(nameof(Index));
	}
}