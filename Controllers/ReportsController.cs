using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Models.ViewModels;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reports
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.Today.AddDays(-30);
            var end = endDate ?? DateTime.Today.AddDays(1);

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var completedOrders = orders.Where(o => o.Status == OrderStatus.Completed).ToList();
            var cancelledOrders = orders.Where(o => o.Status == OrderStatus.Cancelled).ToList();

            // Category sales
            var categorySales = orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.MenuItem?.Category ?? "Unknown")
                .Select(g => new CategorySalesData
                {
                    Category = g.Key,
                    TotalSales = g.Sum(oi => oi.Subtotal),
                    TotalQuantity = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(c => c.TotalSales)
                .ToList();

            // Top selling items
            var topSellingItems = orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => new { oi.MenuItem?.FoodName, oi.MenuItem?.Category })
                .Select(g => new TopSellingItemData
                {
                    FoodName = g.Key.FoodName ?? "Unknown",
                    Category = g.Key.Category ?? "Unknown",
                    TotalQuantity = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Subtotal)
                })
                .OrderByDescending(t => t.TotalQuantity)
                .Take(10)
                .ToList();

            // Payment method summary
            var payments = await _context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate < end)
                .ToListAsync();

            var paymentMethodSummary = payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new PaymentMethodSummaryData
                {
                    Method = g.Key,
                    Count = g.Count(),
                    TotalAmount = g.Sum(p => p.Amount)
                })
                .OrderByDescending(p => p.TotalAmount)
                .ToList();

            // Daily sales chart data
            var dailySales = completedOrders
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new DailySalesChartData
                {
                    Date = g.Key.ToString("dd MMM"),
                    Amount = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(d => d.Date)
                .ToList();

            // Waiter performance
            var waiterPerformance = orders
                .Where(o => o.Status != OrderStatus.Cancelled && !string.IsNullOrEmpty(o.CreatedBy))
                .GroupBy(o => o.CreatedBy!)
                .Select(g => new WaiterOrderData
                {
                    WaiterName = g.Key,
                    OrderCount = g.Count(),
                    TotalValue = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(w => w.OrderCount)
                .ToList();

            var viewModel = new ReportViewModel
            {
                StartDate = start,
                EndDate = end.AddDays(-1),
                TotalSales = completedOrders.Sum(o => o.TotalAmount),
                TotalOrders = orders.Count,
                CancelledOrders = cancelledOrders.Count,
                AverageOrderValue = completedOrders.Count > 0 ? completedOrders.Average(o => o.TotalAmount) : 0,
                Orders = orders,
                CategorySales = categorySales,
                TopSellingItems = topSellingItems,
                PaymentMethodSummary = paymentMethodSummary,
                DailySales = dailySales,
                WaiterPerformance = waiterPerformance
            };

            return View(viewModel);
        }
    }
}
