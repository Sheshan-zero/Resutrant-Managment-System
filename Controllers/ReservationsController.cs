using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Models.ViewModels;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Waiter")]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index(string? status, DateTime? date)
        {
            var query = _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.Table)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReservationStatus>(status, out var resStatus))
            {
                query = query.Where(r => r.Status == resStatus);
            }

            if (date.HasValue)
            {
                query = query.Where(r => r.ReservationDate.Date == date.Value.Date);
            }

            ViewBag.CurrentStatus = status;
            ViewBag.CurrentDate = date?.ToString("yyyy-MM-dd");
            ViewBag.Statuses = Enum.GetValues<ReservationStatus>();

            var reservations = await query.OrderByDescending(r => r.ReservationDate).ThenBy(r => r.TimeSlot).ToListAsync();
            return View(reservations);
        }

        // GET: Reservations/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new ReservationCreateViewModel
            {
                Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync(),
                Tables = await _context.Tables.Where(t => t.Status != TableStatus.Occupied).OrderBy(t => t.TableNumber).ToListAsync()
            };
            return View(viewModel);
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var reservation = new Reservation
                {
                    CustomerId = viewModel.CustomerId,
                    TableId = viewModel.TableId,
                    ReservationDate = viewModel.ReservationDate,
                    TimeSlot = viewModel.TimeSlot,
                    GuestCount = viewModel.GuestCount,
                    Notes = viewModel.Notes,
                    Status = ReservationStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Reservation created successfully!";
                return RedirectToAction(nameof(Index));
            }

            viewModel.Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync();
            viewModel.Tables = await _context.Tables.Where(t => t.Status != TableStatus.Occupied).OrderBy(t => t.TableNumber).ToListAsync();
            return View(viewModel);
        }

        // POST: Reservations/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ReservationStatus status)
        {
            var reservation = await _context.Reservations.Include(r => r.Table).FirstOrDefaultAsync(r => r.ReservationId == id);
            if (reservation == null) return NotFound();

            reservation.Status = status;

            // Update table status based on reservation
            if (reservation.Table != null)
            {
                if (status == ReservationStatus.Confirmed)
                {
                    reservation.Table.Status = TableStatus.Reserved;
                }
                else if (status == ReservationStatus.Completed || status == ReservationStatus.Cancelled)
                {
                    reservation.Table.Status = TableStatus.Available;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Reservation status updated to {status}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Reservation deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
