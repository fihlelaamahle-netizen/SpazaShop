using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Data;
using SpazaShop.Models;

namespace SpazaShop.Controllers;

[Authorize]
public class CheckoutController : Controller
{
	private readonly ApplicationDbContext _db;
	public CheckoutController(ApplicationDbContext db) => _db = db;
	private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

	public IActionResult Index() => View(new CheckoutForm());

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Index(CheckoutForm form)
	{
		var cart = HttpContext.Session.GetCart();
		if (!cart.Any()) return RedirectToAction("Index", "Cart");
		if (!ModelState.IsValid) return View(form);

		var products = await _db.Products.Where(p => cart.Keys.Contains(p.Id)).ToListAsync();
		var order = new Order { UserId = UserId, Name = form.Name, Phone = form.Phone, Address = form.Address };

		foreach (var p in products)
		{
			var qty = cart[p.Id];
			if (qty > p.Stock)
			{
				ModelState.AddModelError("", $"Only {p.Stock} of {p.Name} left. Please update your cart.");
				return View(form);
			}
			p.Stock -= qty;
			order.Items.Add(new OrderItem { ProductName = p.Name, Price = p.Price, Quantity = qty });
		}

		order.Total = order.Items.Sum(i => i.Price * i.Quantity);
		_db.Orders.Add(order);
		await _db.SaveChangesAsync();
		HttpContext.Session.Remove("cart");
		return RedirectToAction(nameof(MyOrders));
	}

	public async Task<IActionResult> MyOrders() =>
		View(await _db.Orders.Include(o => o.Items)
			.Where(o => o.UserId == UserId)
			.OrderByDescending(o => o.Id).ToListAsync());
}