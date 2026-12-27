using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpazaShop.Data;

namespace SpazaShop.Controllers;

[Authorize]
public class PaymentController : Controller
{
	private readonly ApplicationDbContext _db;
	private readonly IConfiguration _config;
	public PaymentController(ApplicationDbContext db, IConfiguration config) { _db = db; _config = config; }

	public async Task<IActionResult> Pay(int id)
	{
		var order = await _db.Orders.FindAsync(id);
		if (order == null || order.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return NotFound();

		var back = Url.Action("MyOrders", "Checkout", null, Request.Scheme)!;

		// PayFast needs the fields in this order
		var fields = new List<KeyValuePair<string, string>>
		{
			new("merchant_id", _config["PayFast:MerchantId"]!),
			new("merchant_key", _config["PayFast:MerchantKey"]!),
			new("return_url", back),
			new("cancel_url", back),
			new("m_payment_id", order.Id.ToString()),
			new("amount", order.Total.ToString("0.00", CultureInfo.InvariantCulture)),
			new("item_name", $"SpazaShop order {order.Id}")
		};

		var text = string.Join("&", fields.Select(f => $"{f.Key}={Encode(f.Value)}"))
				   + $"&passphrase={Encode(_config["PayFast:Passphrase"]!)}";
		var signature = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
		fields.Add(new("signature", signature));

		return View(fields);
	}

	private static string Encode(string value) =>
		WebUtility.UrlEncode(value.Trim())
			.Replace("!", "%21").Replace("*", "%2A").Replace("(", "%28").Replace(")", "%29");
}