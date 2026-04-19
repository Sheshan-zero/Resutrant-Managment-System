using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Models.ViewModels;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var sevenDaysAgo = today.AddDays(-6);

            // Top selling items (last 30 days)
            var topSellingItems = await _context.OrderItems
                .Include(oi => oi.MenuItem)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order != null && oi.Order.Status != OrderStatus.Cancelled && oi.Order.OrderDate >= today.AddDays(-30))
                .GroupBy(oi => new { oi.MenuItem!.FoodName, oi.MenuItem.Category })
                .Select(g => new TopSellingItemData
                {
                    FoodName = g.Key.FoodName,
                    Category = g.Key.Category,
                    TotalQuantity = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Subtotal)
                })
                .OrderByDescending(t => t.TotalQuantity)
                .Take(5)
                .ToListAsync();

            // Daily sales for last 7 days
            var recentOrders = await _context.Orders
                .Where(o => o.Status == OrderStatus.Completed && o.OrderDate >= sevenDaysAgo)
                .ToListAsync();

            var dailySales = Enumerable.Range(0, 7)
                .Select(i => sevenDaysAgo.AddDays(i))
                .Select(date => new DailySalesChartData
                {
                    Date = date.ToString("dd MMM"),
                    Amount = recentOrders.Where(o => o.OrderDate.Date == date).Sum(o => o.TotalAmount),
                    OrderCount = recentOrders.Count(o => o.OrderDate.Date == date)
                })
                .ToList();

            var viewModel = new DashboardViewModel
            {
                TotalOrders = await _context.Orders.CountAsync(),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalRevenue = await _context.Payments.SumAsync(p => (decimal?)p.Amount) ?? 0,
                TodayRevenue = await _context.Payments
                    .Where(p => p.PaymentDate.Date == today)
                    .SumAsync(p => (decimal?)p.Amount) ?? 0,
                LowStockItems = await _context.MenuItems.CountAsync(m => m.QuantityAvailable <= m.LowStockThreshold && m.QuantityAvailable > 0),
                PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing),
                CompletedOrdersToday = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed && o.OrderDate.Date == today),
                TablesAvailable = await _context.Tables.CountAsync(t => t.Status == TableStatus.Available),
                TablesOccupied = await _context.Tables.CountAsync(t => t.Status == TableStatus.Occupied),
                TablesReserved = await _context.Tables.CountAsync(t => t.Status == TableStatus.Reserved),
                RecentOrders = await _context.Orders
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(10)
                    .ToListAsync(),
                RecentPayments = await _context.Payments
                    .Include(p => p.Order)
                        .ThenInclude(o => o!.Customer)
                    .OrderByDescending(p => p.PaymentDate)
                    .Take(5)
                    .ToListAsync(),
                LowStockMenuItems = await _context.MenuItems
                    .Where(m => m.QuantityAvailable <= m.LowStockThreshold && m.QuantityAvailable > 0)
                    .OrderBy(m => m.QuantityAvailable)
                    .Take(5)
                    .ToListAsync(),
                TopSellingItems = topSellingItems,
                DailySales = dailySales
            };

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
