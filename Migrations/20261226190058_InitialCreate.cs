using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SpazaShop.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Groceries" },
                    { 2, "Drinks" },
                    { 3, "Bakery" },
                    { 4, "Toys" },
                    { 5, "Toiletries" },
                    { 6, "Stationery" },
                    { 7, "Chocolates" },
                    { 8, "Breakfast Cereals" },
                    { 9, "Dairy" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 3, "/images/bread.jpg", "Albany White Bread 700g", 18.99m, 20 },
                    { 2, 1, "/images/maize.jpg", "White Star Maize Meal 2.5kg", 39.99m, 10 },
                    { 3, 2, "/images/cola.jpg", "Coca-Cola", 24.99m, 30 },
                    { 4, 3, "/images/brownbread.jpg", "Albany Brown Bread 700g", 15.99m, 0 },
                    { 5, 4, "/images/toycar.jpg", "Toy Car", 49.99m, 5 },
                    { 6, 5, "/images/pads.jpg", "Stayfree Maxi Regular Pads 10s", 22.99m, 15 },
                    { 7, 5, "/images/liners.jpg", "Kotex Daily Protect Liners 20s", 19.99m, 0 },
                    { 8, 6, "/images/pencil.jpg", "Staedtler HB Pencil", 12.99m, 3 },
                    { 9, 1, "/images/whitesugar.jpg", "Huletts White Sugar 1kg", 27.95m, 20 },
                    { 10, 1, "/images/brownsugar.jpg", "Huletts SunSweet Brown Sugar 2kg", 54.95m, 12 },
                    { 11, 7, "/images/topdeck.jpg", "Cadbury Top Deck 80g", 24.95m, 25 },
                    { 12, 7, "/images/kitkat.jpg", "Nestle KitKat 135g", 47.95m, 18 },
                    { 13, 7, "/images/milkybar.jpg", "Nestle Milkybar", 24.95m, 4 },
                    { 14, 8, "/images/weetbix.jpg", "Bokomo Weet-Bix 1.35kg", 84.95m, 10 },
                    { 15, 8, "/images/allbran.jpg", "Kellogg's All Bran Flakes 500g", 64.95m, 8 },
                    { 16, 8, "/images/cornflakes.jpg", "Kellogg's Corn Flakes 1.2kg", 95.95m, 7 },
                    { 17, 8, "/images/oats.jpg", "Jungle Oats 1kg", 39.95m, 15 },
                    { 18, 8, "/images/cocopops.jpg", "Kellogg's Coco Pops 350g", 59.95m, 0 },
                    { 19, 8, "/images/milo.jpg", "Nestle Milo Cereal", 54.95m, 9 },
                    { 20, 9, "/images/milk.jpg", "Clover Full Cream Long Life Milk 1L", 21.95m, 24 },
                    { 21, 4, "/images/giraffe.jpg", "Wild Tribe Plush Giraffe", 159.99m, 8 },
                    { 22, 4, "/images/phone.jpg", "Fisher-Price Chatter Telephone", 289.00m, 6 },
                    { 23, 4, "/images/walker.jpg", "Fisher-Price 2-in-1 Penguin Walker", 699.90m, 3 },
                    { 24, 4, "/images/husky.jpg", "Husky Plush Toy", 630.66m, 4 },
                    { 25, 4, "/images/bike.jpg", "Ride-On Scooter", 299.00m, 5 },
                    { 26, 4, "/images/kidslaptop.jpg", "Playgroup My First Laptop", 199.00m, 7 },
                    { 27, 4, "/images/tablet.jpg", "Kids Learning Tablet", 149.00m, 10 },
                    { 28, 4, "/images/bugatti.jpg", "Bburago Bugatti Bolide 1:18", 912.00m, 2 },
                    { 29, 4, "/images/leaptop.jpg", "LeapFrog Leaptop", 799.90m, 0 },
                    { 30, 4, "/images/kitchen.jpg", "73 Piece Pretend Play Kitchen Set", 699.00m, 4 },
                    { 31, 4, "/images/firetruck.jpg", "Cogo Fire Truck Blocks 249 Piece", 495.00m, 6 },
                    { 32, 9, "/images/almondchoc.jpg", "Almond Breeze Chocolate Almond Milk 1L", 41.99m, 10 },
                    { 33, 9, "/images/freshmilk2l.jpg", "Dairy Fresh Cream Milk 2L", 29.95m, 12 },
                    { 34, 9, "/images/almondbarista.jpg", "Almond Breeze Barista Blend 1L", 59.00m, 6 },
                    { 35, 9, "/images/ayrshire.jpg", "Ayrshire Full Cream Milk 1L", 31.99m, 8 },
                    { 36, 9, "/images/firstchoice.jpg", "First Choice UHT Full Cream Milk 6x1L", 90.00m, 5 },
                    { 37, 9, "/images/milkbottle.jpg", "Dairy Corporation Full Cream Milk Bottle", 11.99m, 20 },
                    { 38, 9, "/images/lowfatmilk.jpg", "Hancor Fresh Low Fat Milk", 29.99m, 9 },
                    { 39, 9, "/images/yoghurt.jpg", "Clover Low Fat Plain Yoghurt", 34.99m, 7 },
                    { 40, 9, "/images/macadamia.jpg", "ButtaNutt Macadamia Milk 1L", 49.99m, 4 },
                    { 41, 9, "/images/cottagecheese.jpg", "Woolworths Fat Free Cottage Cheese 250g", 32.99m, 0 },
                    { 42, 9, "/images/milksachet.jpg", "Dairy Corporation Full Cream Milk Sachet", 15.99m, 15 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
