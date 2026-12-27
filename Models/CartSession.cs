using System.Text.Json;

namespace SpazaShop.Models;

public static class CartSession
{
	public static Dictionary<int, int> GetCart(this ISession s) =>
		JsonSerializer.Deserialize<Dictionary<int, int>>(s.GetString("cart") ?? "{}")!;

	public static void SaveCart(this ISession s, Dictionary<int, int> cart) =>
		s.SetString("cart", JsonSerializer.Serialize(cart));
}