using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Models.ViewModels;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index(string? paymentMethod, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Payments
                .Include(p => p.Order)
                    .ThenInclude(o => o!.Customer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(paymentMethod))
            {
                query = query.Where(p => p.PaymentMethod == paymentMethod);
            }

            if (startDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate < endDate.Value.AddDays(1));
            }

            var payments = await query.OrderByDescending(p => p.PaymentDate).ToListAsync();

            var viewModel = new PaymentIndexViewModel
            {
                Payments = payments,
                PaymentMethod = paymentMethod,
                StartDate = startDate,
                EndDate = endDate
            };

            return View(viewModel);
        }

        // GET: Payments/Create?orderId=5
        public async Task<IActionResult> Create(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null) return NotFound();

            if (order.Payment != null)
            {
                TempData["Error"] = "Payment has already been recorded for this order.";
                return RedirectToAction("Details", "Orders", new { id = orderId });
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                TempData["Error"] = "Cannot process payment for a cancelled order.";
                return RedirectToAction("Details", "Orders", new { id = orderId });
            }

            var viewModel = new PaymentCreateViewModel
            {
                OrderId = orderId,
                Order = order
            };

            return View(viewModel);
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentCreateViewModel viewModel)
        {
            var order = await _context.Orders
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == viewModel.OrderId);

            if (order == null) return NotFound();

            if (order.Payment != null)
            {
                TempData["Error"] = "Payment has already been recorded for this order.";
                return RedirectToAction("Details", "Orders", new { id = viewModel.OrderId });
            }

            var payment = new Payment
            {
                OrderId = viewModel.OrderId,
                PaymentMethod = viewModel.PaymentMethod,
                Amount = order.TotalAmount,
                PaymentDate = DateTime.Now,
                ProcessedBy = User.Identity?.Name
            };

            _context.Payments.Add(payment);

            // Mark order as completed
            order.Status = OrderStatus.Completed;
            order.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Payment of {payment.Amount:C} recorded successfully!";
            return RedirectToAction(nameof(Receipt), new { id = payment.PaymentId });
        }

        // GET: Payments/Receipt/5
        public async Task<IActionResult> Receipt(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Order)
                    .ThenInclude(o => o!.Customer)
                .Include(p => p.Order)
                    .ThenInclude(o => o!.Table)
                .Include(p => p.Order)
                    .ThenInclude(o => o!.OrderItems)
                        .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null) return NotFound();

            return View(payment);
        }
    }
}
