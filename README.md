# Smart Food Delivery

A simple ASP.NET Core MVC app for managing menu items, delivery orders, and driver assignments.

## What this project does

- Manage menu items with create/read/update/delete operations.
- Create customer orders from menu items.
- Assign delivery drivers to orders.
- Track order status from pending to delivered.
- Store data in a local SQLite database for easy setup.


## How to run

1. Open a terminal in `\SmartFoodDelivery`
2. Run `dotnet restore`
3. Run `dotnet run`
4. Open the URL shown in the terminal, typically `https://localhost:5001` (but anyway link will be printed in cmd)

## Project structure

- `Controllers/` - MVC controllers for UI actions.
- `Models/` - domain models and view models.
- `Data/` - Entity Framework Core SQLite context, repository, and sample seed data.
- `Services/` - business logic and application rules.
- `Patterns/` - simple implementations of common design patterns.
- `Views/` - Razor views for the web UI.

