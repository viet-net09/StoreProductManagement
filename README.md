# Store & Product Management Web Application

An **ASP.NET Core 6 MVC** store and product catalog web application connected to **MS SQL Server** via **Entity Framework Core**.

## Features

- **Storefront Catalog (`StoreController`):** Displays products with custom attribute routing (`/` and `/Cate/{cateId}`) for category-based filtering.
- **Product Detail View:** Shows pricing, sale pricing, category metadata, availability status, and descriptions.
- **Admin CRUD Management (`ProductController`):** Full asynchronous Create, Read, Update, and Delete workflows with category dropdown binding, server/client-side Data Annotations validation, and Anti-Forgery Token (`[ValidateAntiForgeryToken]`) protection.
- **EF Core Data Access:** Fluent API schema configuration (`StoreContext`), Dependency Injection, `.AsNoTracking()` read queries, and eager loading (`.Include()`) to avoid N+1 queries.

## Tech Stack

- **Backend:** C#, .NET 6, ASP.NET Core MVC, Entity Framework Core 6, LINQ
- **Database:** MS SQL Server (T-SQL)
- **Frontend:** Razor Views, Bootstrap 5, HTML5, CSS3, JavaScript

## Getting Started

1. **Create the MS SQL Server database:**
   Run `database/schema_and_seed.sql` in SQL Server Management Studio (SSMS) or Azure Data Studio.

2. **Configure connection string:**
   Update `ConnectionStrings:DefaultConnection` in `StoreProductManagement/appsettings.json` to match your local SQL Server instance.

3. **Build and run:**
   ```bash
   dotnet restore StoreProductManagement.sln
   dotnet run --project StoreProductManagement/StoreProductManagement.csproj
   ```
