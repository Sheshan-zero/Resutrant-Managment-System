using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Models.ViewModels;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string? status, string? searchString, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Payment)
                .Include(o => o.Table)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var orderStatus))
            {
                query = query.Where(o => o.Status == orderStatus);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(o => o.Customer != null && o.Customer.CustomerName.Contains(searchString));
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate < endDate.Value.AddDays(1));
            }

            var totalItems = await query.CountAsync();
            int pageSize = 20;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModel = new OrderIndexViewModel
            {
                Orders = orders,
                SearchString = searchString,
                Status = status,
                StartDate = startDate,
                EndDate = endDate,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize
            };

            ViewBag.Statuses = Enum.GetValues<OrderStatus>();

            return View(viewModel);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new OrderCreateViewModel
            {
                Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync(),
                MenuItems = await _context.MenuItems
                    .Where(m => m.Status == MenuItemStatus.Available && m.QuantityAvailable > 0)
                    .OrderBy(m => m.Category)
                    .ThenBy(m => m.FoodName)
                    .ToListAsync(),
                Tables = await _context.Tables
                    .Where(t => t.Status == TableStatus.Available || t.Status == TableStatus.Reserved)
                    .OrderBy(t => t.TableNumber)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel viewModel)
        {
            // Remove null/empty items
            viewModel.Items = viewModel.Items?.Where(i => i.FoodId > 0 && i.Quantity > 0).ToList() ?? new List<OrderItemViewModel>();

            if (viewModel.Items.Count == 0)
            {
                ModelState.AddModelError("", "Please add at least one item to the order.");
            }

            if (!ModelState.IsValid || viewModel.Items.Count == 0)
            {
                viewModel.Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync();
                viewModel.MenuItems = await _context.MenuItems
                    .Where(m => m.Status == MenuItemStatus.Available && m.QuantityAvailable > 0)
                    .OrderBy(m => m.Category).ThenBy(m => m.FoodName).ToListAsync();
                viewModel.Tables = await _context.Tables
                    .Where(t => t.Status == TableStatus.Available || t.Status == TableStatus.Reserved)
                    .OrderBy(t => t.TableNumber).ToListAsync();
                return View(viewModel);
            }

            // Validate stock availability
            foreach (var item in viewModel.Items)
            {
                var menuItem = await _context.MenuItems.FindAsync(item.FoodId);
                if (menuItem == null)
                {
                    ModelState.AddModelError("", $"Menu item not found.");
                    break;
                }
                if (menuItem.QuantityAvailable < item.Quantity)
                {
                    ModelState.AddModelError("", $"Insufficient stock for {menuItem.FoodName}. Available: {menuItem.QuantityAvailable}");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                viewModel.Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync();
                viewModel.MenuItems = await _context.MenuItems
                    .Where(m => m.Status == MenuItemStatus.Available && m.QuantityAvailable > 0)
                    .OrderBy(m => m.Category).ThenBy(m => m.FoodName).ToListAsync();
                viewModel.Tables = await _context.Tables
                    .Where(t => t.Status == TableStatus.Available || t.Status == TableStatus.Reserved)
                    .OrderBy(t => t.TableNumber).ToListAsync();
                return View(viewModel);
            }

            // Create the order
            var order = new Order
            {
                CustomerId = viewModel.CustomerId,
                TableId = viewModel.TableId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                TotalAmount = 0,
                CreatedBy = User.Identity?.Name,
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal totalAmount = 0;

            foreach (var item in viewModel.Items)
            {
                var menuItem = await _context.MenuItems.FindAsync(item.FoodId);
                if (menuItem == null) continue;

                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    FoodId = item.FoodId,
                    Quantity = item.Quantity,
                    UnitPrice = menuItem.Price,
                    Subtotal = menuItem.Price * item.Quantity
                };

                totalAmount += orderItem.Subtotal;

                // Reduce stock
                menuItem.QuantityAvailable -= item.Quantity;
                if (menuItem.QuantityAvailable <= 0)
                {
                    menuItem.Status = MenuItemStatus.OutOfStock;
                    menuItem.QuantityAvailable = 0;
                }

                _context.OrderItems.Add(orderItem);
            }

            order.TotalAmount = totalAmount;

            // Mark table as occupied if assigned
            if (viewModel.TableId.HasValue)
            {
                var table = await _context.Tables.FindAsync(viewModel.TableId.Value);
                if (table != null)
                {
                    table.Status = TableStatus.Occupied;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Order #{order.OrderId} created successfully! Total: {totalAmount:C}";
            return RedirectToAction(nameof(Details), new { id = order.OrderId });
        }

        // POST: Orders/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
        {
            var order = await _context.Orders.Include(o => o.Table).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();

            // Prevent editing paid orders unless admin
            if (order.Status == OrderStatus.Completed && order.Payment != null && !User.IsInRole("Admin"))
            {
                TempData["Error"] = "Cannot modify a paid order. Contact an administrator.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // If cancelling, restore stock
            if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
            {
                var orderItems = await _context.OrderItems.Include(oi => oi.MenuItem).Where(oi => oi.OrderId == id).ToListAsync();
                foreach (var item in orderItems)
                {
                    if (item.MenuItem != null)
                    {
                        item.MenuItem.QuantityAvailable += item.Quantity;
                        if (item.MenuItem.QuantityAvailable > 0)
                        {
                            item.MenuItem.Status = MenuItemStatus.Available;
                        }
                    }
                }

                // Free up table
                if (order.Table != null)
                {
                    order.Table.Status = TableStatus.Available;
                }
            }

            // Free up table when order is completed
            if (status == OrderStatus.Completed && order.Table != null)
            {
                order.Table.Status = TableStatus.Available;
            }

            order.Status = status;
            order.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Order #{order.OrderId} status updated to {status}.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
