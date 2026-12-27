using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Data;
using SpazaShop.Models;

namespace SpazaShop.Controllers;

public class HomeController : Controller
{
	private readonly ApplicationDbContext _db;
	public HomeController(ApplicationDbContext db) => _db = db;

	public async Task<IActionResult> Index()
	{
		ViewBag.Categories = await _db.Categories.ToListAsync();
		return View(await _db.Products.Include(p => p.Category).ToListAsync());
	}

	public IActionResult Privacy() => View();

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error() =>
		View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}