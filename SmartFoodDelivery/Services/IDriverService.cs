using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Services;

public interface IDriverService
{
    Task<List<Driver>> GetDriversAsync();
    Task<Driver?> GetDriverAsync(int id);
    Task AddDriverAsync(Driver driver);
    Task UpdateDriverAsync(Driver driver);
    Task DeleteDriverAsync(int id);
    Task<List<Driver>> GetAvailableDriversAsync();
}
