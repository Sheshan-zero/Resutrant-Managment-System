using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize]
    public class TablesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TablesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tables
        public async Task<IActionResult> Index()
        {
            var tables = await _context.Tables
                .Include(t => t.Orders.Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled))
                    .ThenInclude(o => o.Customer)
                .OrderBy(t => t.TableNumber)
                .ToListAsync();

            return View(tables);
        }

        // GET: Tables/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Table table)
        {
            if (await _context.Tables.AnyAsync(t => t.TableNumber == table.TableNumber))
            {
                ModelState.AddModelError("TableNumber", "A table with this number already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(table);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Table {table.TableNumber} created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }

        // GET: Tables/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var table = await _context.Tables.FindAsync(id);
            if (table == null) return NotFound();

            return View(table);
        }

        // POST: Tables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Table table)
        {
            if (id != table.TableId) return NotFound();

            if (await _context.Tables.AnyAsync(t => t.TableNumber == table.TableNumber && t.TableId != id))
            {
                ModelState.AddModelError("TableNumber", "A table with this number already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(table);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Table {table.TableNumber} updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tables.Any(t => t.TableId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }

        // POST: Tables/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, TableStatus status)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null) return NotFound();

            table.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Table {table.TableNumber} status updated to {status}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Tables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table = await _context.Tables
                .Include(t => t.Orders)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.TableId == id);

            if (table != null)
            {
                if (table.Orders.Any(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled))
                {
                    TempData["Error"] = "Cannot delete table with active orders.";
                    return RedirectToAction(nameof(Index));
                }
                if (table.Reservations.Any(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed))
                {
                    TempData["Error"] = "Cannot delete table with active reservations.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Tables.Remove(table);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Table {table.TableNumber} deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
