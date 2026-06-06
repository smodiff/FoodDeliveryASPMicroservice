using Microsoft.AspNetCore.Mvc;
using SmartFoodDelivery.Models;
using SmartFoodDelivery.Patterns;
using SmartFoodDelivery.Services;

namespace SmartFoodDelivery.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IMenuService _menuService;
    private readonly IDriverService _driverService;

    public OrdersController(
        IOrderService orderService,
        IMenuService menuService,
        IDriverService driverService)
    {
        _orderService = orderService;
        _menuService = menuService;
        _driverService = driverService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetOrdersAsync();
        return View(orders);
    }

    public async Task<IActionResult> Create()
    {
        var menuItems = await _menuService.GetMenuItemsAsync();
        var drivers = await _driverService.GetDriversAsync();
        var viewModel = new OrderCreateViewModel
        {
            MenuItems = menuItems,
            Drivers = drivers,
            DriverId = null
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.MenuItems = await _menuService.GetMenuItemsAsync();
            viewModel.Drivers = await _driverService.GetDriversAsync();
            return View(viewModel);
        }

        try
        {
            var orderBuilder = new OrderBuilder()
                .ForCustomer(viewModel.CustomerName, viewModel.CustomerAddress);

            foreach (var menuItemId in viewModel.SelectedMenuItemIds.Distinct())
            {
                var menuItem = await _menuService.GetMenuItemAsync(menuItemId);
                if (menuItem is null)
                {
                    continue;
                }

                orderBuilder.AddItem(menuItem, 1);
            }

            var order = orderBuilder.Build();
            if (viewModel.DriverId.HasValue)
            {
                var driver = await _driverService.GetDriverAsync(viewModel.DriverId.Value);
                order.DriverId = driver?.Id;
            }

            var createCommand = new CreateOrderCommand(_orderService, order);
            await createCommand.ExecuteAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            viewModel.MenuItems = await _menuService.GetMenuItemsAsync();
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        var drivers = await _driverService.GetDriversAsync();
        var viewModel = new OrderEditViewModel
        {
            Id = order.Id,
            Status = order.Status,
            DriverId = order.DriverId,
            Drivers = drivers
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrderEditViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            viewModel.Drivers = await _driverService.GetDriversAsync();
            return View(viewModel);
        }

        try
        {
            await _orderService.UpdateOrderStatusAsync(viewModel.Id, viewModel.Status);
            await _orderService.AssignDriverAsync(viewModel.Id, viewModel.DriverId);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            viewModel.Drivers = await _driverService.GetDriversAsync();
            return View(viewModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _orderService.DeleteOrderAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
