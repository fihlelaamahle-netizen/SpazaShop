using System.ComponentModel.DataAnnotations;

namespace SpazaShop.Models;

public class CheckoutForm
{
	[Required] public string Name { get; set; } = "";
	[Required, Phone] public string Phone { get; set; } = "";
	[Required] public string Address { get; set; } = "";
}

public class Order
{
	public int Id { get; set; }
	public string UserId { get; set; } = "";
	public string Name { get; set; } = "";
	public string Phone { get; set; } = "";
	public string Address { get; set; } = "";
	public DateTime CreatedAt { get; set; } = DateTime.Now;
	public decimal Total { get; set; }
	public List<OrderItem> Items { get; set; } = new();
	public string Status { get; set; } = "Awaiting payment";
}

public class OrderItem
{
	public int Id { get; set; }
	public int OrderId { get; set; }
	public string ProductName { get; set; } = "";
	public decimal Price { get; set; }
	public int Quantity { get; set; }
}