using Microsoft.EntityFrameworkCore;
using SmartFoodDelivery.Data;
using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Services;

public class MenuService : IMenuService
{
    private readonly IDataRepository<MenuItem> _menuRepository;

    public MenuService(IDataRepository<MenuItem> menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public async Task<List<MenuItem>> GetMenuItemsAsync()
    {
        return await _menuRepository.GetAllAsync();
    }

    public async Task<MenuItem?> GetMenuItemAsync(int id)
    {
        return await _menuRepository.GetByIdAsync(id);
    }

    public async Task AddMenuItemAsync(MenuItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            throw new ArgumentException("Menu item name is required.", nameof(item.Name));
        }

        await _menuRepository.AddAsync(item);
    }

    public async Task UpdateMenuItemAsync(MenuItem item)
    {
        await _menuRepository.UpdateAsync(item);
    }

    public async Task DeleteMenuItemAsync(int id)
    {
        await _menuRepository.DeleteAsync(id);
    }

    public async Task<List<MenuItem>> SearchAsync(string term)
    {
        var allItems = await _menuRepository.GetAllAsync();
        return allItems
            .Where(item => item.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || item.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
                || item.Category.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
