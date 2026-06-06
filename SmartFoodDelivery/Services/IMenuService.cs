using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Services;

public interface IMenuService
{
    Task<List<MenuItem>> GetMenuItemsAsync();
    Task<MenuItem?> GetMenuItemAsync(int id);
    Task AddMenuItemAsync(MenuItem item);
    Task UpdateMenuItemAsync(MenuItem item);
    Task DeleteMenuItemAsync(int id);
    Task<List<MenuItem>> SearchAsync(string term);
}
