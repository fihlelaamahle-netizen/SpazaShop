using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SpazaShop.Models;

namespace SpazaShop.Data;

public class ApplicationDbContext : IdentityDbContext
{
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options) { }

	public DbSet<Category> Categories => Set<Category>();
	public DbSet<Product> Products => Set<Product>();
	public DbSet<Order> Orders => Set<Order>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		string[] categories = { "Groceries", "Drinks", "Bakery", "Toys", "Toiletries",
								"Stationery", "Chocolates", "Breakfast Cereals", "Dairy" };
		builder.Entity<Category>().HasData(
			categories.Select((name, i) => new Category { Id = i + 1, Name = name }).ToArray());

		static Product P(int id, string name, decimal price, int stock, int category, string image) =>
			new Product
			{
				Id = id,
				Name = name,
				Price = price,
				Stock = stock,
				CategoryId = category,
				ImageUrl = $"/images/{image}.jpg"
			};

		builder.Entity<Product>().HasData(
			P(1, "Albany White Bread 700g", 18.99m, 20, 3, "bread"),
			P(2, "White Star Maize Meal 2.5kg", 39.99m, 10, 1, "maize"),
			P(3, "Coca-Cola", 24.99m, 30, 2, "cola"),
			P(4, "Albany Brown Bread 700g", 15.99m, 0, 3, "brownbread"),
			P(5, "Toy Car", 49.99m, 5, 4, "toycar"),
			P(6, "Stayfree Maxi Regular Pads 10s", 22.99m, 15, 5, "pads"),
			P(7, "Kotex Daily Protect Liners 20s", 19.99m, 0, 5, "liners"),
			P(8, "Staedtler HB Pencil", 12.99m, 3, 6, "pencil"),
			P(9, "Huletts White Sugar 1kg", 27.95m, 20, 1, "whitesugar"),
			P(10, "Huletts SunSweet Brown Sugar 2kg", 54.95m, 12, 1, "brownsugar"),
			P(11, "Cadbury Top Deck 80g", 24.95m, 25, 7, "topdeck"),
			P(12, "Nestle KitKat 135g", 47.95m, 18, 7, "kitkat"),
			P(13, "Nestle Milkybar", 24.95m, 4, 7, "milkybar"),
			P(14, "Bokomo Weet-Bix 1.35kg", 84.95m, 10, 8, "weetbix"),
			P(15, "Kellogg's All Bran Flakes 500g", 64.95m, 8, 8, "allbran"),
			P(16, "Kellogg's Corn Flakes 1.2kg", 95.95m, 7, 8, "cornflakes"),
			P(17, "Jungle Oats 1kg", 39.95m, 15, 8, "oats"),
			P(18, "Kellogg's Coco Pops 350g", 59.95m, 0, 8, "cocopops"),
			P(19, "Nestle Milo Cereal", 54.95m, 9, 8, "milo"),
			P(20, "Clover Full Cream Long Life Milk 1L", 21.95m, 24, 9, "milk"),
			P(21, "Wild Tribe Plush Giraffe", 159.99m, 8, 4, "giraffe"),
			P(22, "Fisher-Price Chatter Telephone", 289.00m, 6, 4, "phone"),
			P(23, "Fisher-Price 2-in-1 Penguin Walker", 699.90m, 3, 4, "walker"),
			P(24, "Husky Plush Toy", 630.66m, 4, 4, "husky"),
			P(25, "Ride-On Scooter", 299.00m, 5, 4, "bike"),
			P(26, "Playgroup My First Laptop", 199.00m, 7, 4, "kidslaptop"),
			P(27, "Kids Learning Tablet", 149.00m, 10, 4, "tablet"),
			P(28, "Bburago Bugatti Bolide 1:18", 912.00m, 2, 4, "bugatti"),
			P(29, "LeapFrog Leaptop", 799.90m, 0, 4, "leaptop"),
			P(30, "73 Piece Pretend Play Kitchen Set", 699.00m, 4, 4, "kitchen"),
			P(31, "Cogo Fire Truck Blocks 249 Piece", 495.00m, 6, 4, "firetruck"),
			P(32, "Almond Breeze Chocolate Almond Milk 1L", 41.99m, 10, 9, "almondchoc"),
			P(33, "Dairy Fresh Cream Milk 2L", 29.95m, 12, 9, "freshmilk2l"),
			P(34, "Almond Breeze Barista Blend 1L", 59.00m, 6, 9, "almondbarista"),
			P(35, "Ayrshire Full Cream Milk 1L", 31.99m, 8, 9, "ayrshire"),
			P(36, "First Choice UHT Full Cream Milk 6x1L", 90.00m, 5, 9, "firstchoice"),
			P(37, "Dairy Corporation Full Cream Milk Bottle", 11.99m, 20, 9, "milkbottle"),
			P(38, "Hancor Fresh Low Fat Milk", 29.99m, 9, 9, "lowfatmilk"),
			P(39, "Clover Low Fat Plain Yoghurt", 34.99m, 7, 9, "yoghurt"),
			P(40, "ButtaNutt Macadamia Milk 1L", 49.99m, 4, 9, "macadamia"),
			P(41, "Woolworths Fat Free Cottage Cheese 250g", 32.99m, 0, 9, "cottagecheese"),
			P(42, "Dairy Corporation Full Cream Milk Sachet", 15.99m, 15, 9, "milksachet"));
	}
}