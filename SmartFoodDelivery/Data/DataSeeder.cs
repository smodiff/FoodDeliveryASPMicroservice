using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!context.MenuItems.Any())
        {
            context.MenuItems.AddRange(
                new MenuItem("Margherita Pizza", "Tomato sauce, mozzarella, basil", 9.95m, "Pizza"),
                new MenuItem("Chicken Wrap", "Grilled chicken, lettuce, tomato, garlic sauce", 7.49m, "Sandwich"),
                new MenuItem("Caesar Salad", "Romaine, parmesan, croutons, Caesar dressing", 6.25m, "Salad"));
        }

        if (!context.Drivers.Any())
        {
            context.Drivers.AddRange(
                new Driver("Aisha Patel", "aisha@example.com", "555-1234", "Car"),
                new Driver("Luis Moreno", "luis@example.com", "555-9876", "Scooter"));
        }

        if (!context.Customers.Any())
        {
            context.Customers.AddRange(
                new Customer("Emma Brown", "emma@example.com", "555-4321", "221B Baker Street"),
                new Customer("Noah Lee", "noah@example.com", "555-2468", "12 Pine Avenue"));
        }

        await context.SaveChangesAsync();
    }
}
