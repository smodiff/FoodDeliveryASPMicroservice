using Microsoft.AspNetCore.Mvc;
using SmartFoodDelivery.Models;
using SmartFoodDelivery.Services;

namespace SmartFoodDelivery.Controllers;

public class MenuItemsController : Controller
{
    private readonly IMenuService _menuService;

    public MenuItemsController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    public async Task<IActionResult> Index(string search)
    {
        var menuItems = string.IsNullOrWhiteSpace(search)
            ? await _menuService.GetMenuItemsAsync()
            : await _menuService.SearchAsync(search);

        ViewBag.Search = search;
        return View(menuItems);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuItem menuItem)
    {
        if (!ModelState.IsValid)
        {
            return View(menuItem);
        }

        try
        {
            await _menuService.AddMenuItemAsync(menuItem);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(menuItem);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var menuItem = await _menuService.GetMenuItemAsync(id);
        if (menuItem is null)
        {
            return NotFound();
        }

        return View(menuItem);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MenuItem menuItem)
    {
        if (id != menuItem.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(menuItem);
        }

        try
        {
            await _menuService.UpdateMenuItemAsync(menuItem);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(menuItem);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _menuService.DeleteMenuItemAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
