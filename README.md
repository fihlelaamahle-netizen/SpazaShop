# SpazaShop

An online shop for a spaza shop, built with ASP.NET Core MVC (.NET 9).

## Features
- Product catalogue in categories
- Shopping cart with stock limits
- User accounts with ASP.NET Core Identity
- Checkout and order history
- PayFast payment redirect (the shop does not yet confirm payments)
- Admin area to manage products and view orders

## Built with
C#, ASP.NET Core MVC, Entity Framework Core, SQLite, Razor

## Run it
1. Install the .NET 9 SDK.
2. Add your own settings:
   ```
   dotnet user-secrets set "PayFast:MerchantId" "your-id"
   dotnet user-secrets set "PayFast:MerchantKey" "your-key"
   dotnet user-secrets set "PayFast:Passphrase" "your-passphrase"
   dotnet user-secrets set "AdminEmail" "you@example.com"
   ```
3. Run `dotnet run`. The database is created on first start.
