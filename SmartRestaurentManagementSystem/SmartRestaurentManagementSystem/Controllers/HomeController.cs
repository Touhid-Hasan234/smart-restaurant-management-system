using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public HomeController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.CompanyCount = await _context.Companies.CountAsync();
        ViewBag.UserCount = await _userManager.Users.CountAsync();
        ViewBag.RoleCount = await _roleManager.Roles.CountAsync();

        // Top-Level Business Intelligence Metrics
        var orders = await _context.Orders
            .Include(o => o.RestaurantTable)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .ToListAsync();

        ViewBag.TotalRevenue = orders.Where(o => o.Status == "Paid").Sum(o => o.TotalAmount);
        ViewBag.PendingRevenue = orders.Where(o => o.Status != "Paid").Sum(o => o.TotalAmount);
        ViewBag.TotalOrders = orders.Count;
        ViewBag.ActiveOrders = orders.Count(o => o.Status != "Paid");

        ViewBag.AvailableTables = await _context.RestaurantTables.CountAsync(t => !t.IsOccupied);
        ViewBag.TotalTables = await _context.RestaurantTables.CountAsync();

        // Top Selling Menu Items Analytics
        ViewBag.TopItems = await _context.OrderItems
            .Include(oi => oi.MenuItem)
            .GroupBy(oi => oi.MenuItem != null ? oi.MenuItem.Name : "Unknown")
            .Select(g => new
            {
                Name = g.Key,
                TotalQty = g.Sum(x => x.Quantity),
                TotalSales = g.Sum(x => x.SubTotal)
            })
            .OrderByDescending(x => x.TotalQty)
            .Take(4)
            .ToListAsync();

        // Recent 5 Orders Feed
        ViewBag.RecentOrders = orders.OrderByDescending(o => o.Id).Take(5).ToList();

        return View();
    }

    public IActionResult Privacy() => View();
}