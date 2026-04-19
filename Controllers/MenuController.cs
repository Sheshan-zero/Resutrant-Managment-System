using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Menu
        public async Task<IActionResult> Index(string? searchString, string? category)
        {
            var query = _context.MenuItems.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(m => m.FoodName.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(m => m.Category == category);
            }

            ViewBag.Categories = await _context.MenuItems.Select(m => m.Category).Distinct().ToListAsync();
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentCategory = category;

            var menuItems = await query.OrderBy(m => m.Category).ThenBy(m => m.FoodName).ToListAsync();
            return View(menuItems);
        }

        // GET: Menu/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Menu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem menuItem)
        {
            if (ModelState.IsValid)
            {
                if (menuItem.QuantityAvailable <= 0)
                {
                    menuItem.Status = MenuItemStatus.OutOfStock;
                }

                _context.Add(menuItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Menu item created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(menuItem);
        }

        // GET: Menu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null) return NotFound();

            return View(menuItem);
        }

        // POST: Menu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItem menuItem)
        {
            if (id != menuItem.FoodId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (menuItem.QuantityAvailable <= 0)
                    {
                        menuItem.Status = MenuItemStatus.OutOfStock;
                    }

                    _context.Update(menuItem);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Menu item updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuItemExists(menuItem.FoodId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(menuItem);
        }

        // GET: Menu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var menuItem = await _context.MenuItems.FirstOrDefaultAsync(m => m.FoodId == id);
            if (menuItem == null) return NotFound();

            return View(menuItem);
        }

        // POST: Menu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem != null)
            {
                _context.MenuItems.Remove(menuItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Menu item deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MenuItemExists(int id)
        {
            return _context.MenuItems.Any(e => e.FoodId == id);
        }
    }
}


