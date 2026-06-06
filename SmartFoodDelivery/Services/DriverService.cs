using Microsoft.EntityFrameworkCore;
using SmartFoodDelivery.Data;
using SmartFoodDelivery.Models;

namespace SmartFoodDelivery.Services;

public class DriverService : IDriverService
{
    private readonly IDataRepository<Driver> _driverRepository;

    public DriverService(IDataRepository<Driver> driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<List<Driver>> GetDriversAsync()
    {
        return await _driverRepository.GetAllAsync();
    }

    public async Task<Driver?> GetDriverAsync(int id)
    {
        return await _driverRepository.GetByIdAsync(id);
    }

    public async Task AddDriverAsync(Driver driver)
    {
        if (string.IsNullOrWhiteSpace(driver.Name))
        {
            throw new ArgumentException("Driver name is required.", nameof(driver.Name));
        }

        await _driverRepository.AddAsync(driver);
    }

    public async Task UpdateDriverAsync(Driver driver)
    {
        await _driverRepository.UpdateAsync(driver);
    }

    public async Task DeleteDriverAsync(int id)
    {
        await _driverRepository.DeleteAsync(id);
    }

    public async Task<List<Driver>> GetAvailableDriversAsync()
    {
        var drivers = await _driverRepository.GetAllAsync();
        return drivers.Where(driver => driver.IsAvailable).ToList();
    }
}
