using Microsoft.AspNetCore.Mvc;
using SmartFoodDelivery.Models;
using SmartFoodDelivery.Services;

namespace SmartFoodDelivery.Controllers;

public class DriversController : Controller
{
    private readonly IDriverService _driverService;

    public DriversController(IDriverService driverService)
    {
        _driverService = driverService;
    }

    public async Task<IActionResult> Index()
    {
        var drivers = await _driverService.GetDriversAsync();
        return View(drivers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Driver driver)
    {
        if (!ModelState.IsValid)
        {
            return View(driver);
        }

        await _driverService.AddDriverAsync(driver);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var driver = await _driverService.GetDriverAsync(id);
        if (driver is null)
        {
            return NotFound();
        }

        return View(driver);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Driver driver)
    {
        if (id != driver.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(driver);
        }

        await _driverService.UpdateDriverAsync(driver);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _driverService.DeleteDriverAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
