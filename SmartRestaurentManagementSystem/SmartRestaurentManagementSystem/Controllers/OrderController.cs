using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;
    public OrderController(ApplicationDbContext context) => _context = context;

    // 1. Live Orders List
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.RestaurantTable)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .OrderByDescending(o => o.Id)
            .ToListAsync();
        return View(orders);
    }

    // 2. Live Kitchen Display System (KDS)
    public async Task<IActionResult> Kitchen()
    {
        var activeOrders = await _context.Orders
            .Include(o => o.RestaurantTable)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .Where(o => o.Status == "Pending" || o.Status == "Cooking")
            .OrderBy(o => o.OrderDate)
            .ToListAsync();
        return View(activeOrders);
    }

    // 3. POS Order Creation Page
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Tables = await _context.RestaurantTables
            .OrderBy(t => t.TableNumber)
            .ToListAsync();
        ViewBag.MenuItems = await _context.MenuItems
            .Include(m => m.FoodCategory)
            .Where(m => m.IsAvailable)
            .OrderBy(m => m.Name)
            .ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string customerName, int? restaurantTableId, string orderShift, int[] menuItemIds, int[] quantities)
    {
        if (menuItemIds == null || menuItemIds.Length == 0)
        {
            TempData["Error"] = "Please select at least one food item!";
            return RedirectToAction(nameof(Create));
        }

        DateTime orderTime = DateTime.Now;
        if (orderShift == "Morning") orderTime = DateTime.Today.AddHours(9);
        else if (orderShift == "Lunch") orderTime = DateTime.Today.AddHours(14);
        else if (orderShift == "Evening") orderTime = DateTime.Today.AddHours(18);
        else if (orderShift == "Dinner") orderTime = DateTime.Today.AddHours(21);

        var order = new Order
        {
            OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
            CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName,
            RestaurantTableId = restaurantTableId,
            OrderDate = orderTime.ToUniversalTime(),
            Status = "Pending"
        };

        decimal grandTotal = 0;

        for (int i = 0; i < menuItemIds.Length; i++)
        {
            int qty = (quantities != null && i < quantities.Length && quantities[i] > 0) ? quantities[i] : 1;
            var menu = await _context.MenuItems.FindAsync(menuItemIds[i]);
            if (menu != null)
            {
                decimal sub = menu.Price * qty;
                grandTotal += sub;
                order.OrderItems.Add(new OrderItem
                {
                    MenuItemId = menu.Id,
                    Quantity = qty,
                    UnitPrice = menu.Price,
                    SubTotal = sub
                });
            }
        }

        order.TotalAmount = grandTotal;
        _context.Orders.Add(order);

        if (restaurantTableId.HasValue)
        {
            var table = await _context.RestaurantTables.FindAsync(restaurantTableId.Value);
            if (table != null) table.IsOccupied = true;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // 4. Update Order Status (Pending -> Cooking -> Served -> Paid)
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var order = await _context.Orders
            .Include(o => o.RestaurantTable)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        order.Status = status;

        if (status == "Paid" && order.RestaurantTable != null)
        {
            order.RestaurantTable.IsOccupied = false;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // 5. Download Professional Customer PDF Invoice (QuestPDF)
    [HttpGet]
    public async Task<IActionResult> DownloadInvoice(int id)
    {
        var order = await _context.Orders
            .Include(o => o.RestaurantTable)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        QuestPDF.Settings.License = LicenseType.Community;

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("SMART RESTAURANT ERP").Bold().FontSize(16).FontColor(Colors.DeepPurple.Darken2);
                    col.Item().Text("Official Customer Bill & Tax Invoice").FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.DeepPurple.Lighten2);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text($"Invoice #: {order.OrderNumber}").Bold();
                            c.Item().Text($"Customer: {order.CustomerName}");
                            c.Item().Text($"Table: {(order.RestaurantTable != null ? order.RestaurantTable.TableNumber : "Takeaway")}");
                        });
                        row.RelativeItem().AlignRight().Column(c =>
                        {
                            c.Item().Text($"Date: {order.OrderDate.ToLocalTime():dd MMM yyyy, hh:mm tt}");
                            c.Item().Text($"Status: {order.Status}").Bold().FontColor(order.Status == "Paid" ? Colors.Green.Darken2 : Colors.Orange.Darken2);
                        });
                    });

                    col.Item().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.DeepPurple.Lighten4).Padding(5).Text("Item").Bold();
                            header.Cell().Background(Colors.DeepPurple.Lighten4).Padding(5).AlignCenter().Text("Qty").Bold();
                            header.Cell().Background(Colors.DeepPurple.Lighten4).Padding(5).AlignRight().Text("Price").Bold();
                            header.Cell().Background(Colors.DeepPurple.Lighten4).Padding(5).AlignRight().Text("Total").Bold();
                        });

                        foreach (var item in order.OrderItems)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.MenuItem?.Name ?? "Item");
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignCenter().Text(item.Quantity.ToString());
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"৳{item.UnitPrice:N2}");
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"৳{item.SubTotal:N2}");
                        }
                    });

                    col.Item().AlignRight().PaddingTop(8).Text($"GRAND TOTAL: ৳{order.TotalAmount:N2}").Bold().FontSize(13).FontColor(Colors.DeepPurple.Darken3);
                });

                page.Footer().AlignCenter().Text("Thank you for dining with Smart Restaurant!").FontSize(9).Italic().FontColor(Colors.Grey.Darken1);
            });
        }).GeneratePdf();

        return File(pdfBytes, "application/pdf", $"{order.OrderNumber}.pdf");
    }
}