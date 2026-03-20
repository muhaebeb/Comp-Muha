using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;
using ComputerClub.Models;

namespace ComputerClub.Controllers
{
    [Authorize]
    public class TariffsController : Controller
    {
        private readonly AppDbContext _context;

        public TariffsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Tariffs
        public async Task<IActionResult> Index(string sortOrder, string searchString)
        {
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;

            var tariffs = from t in _context.Tariffs
                          select t;

            if (!String.IsNullOrEmpty(searchString))
            {
                tariffs = tariffs.Where(t => t.Name.Contains(searchString) || 
                                             (t.Description != null && t.Description.Contains(searchString)));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    tariffs = tariffs.OrderByDescending(t => t.Name);
                    break;
                default:
                    tariffs = tariffs.OrderBy(t => t.Name);
                    break;
            }

            return View(await tariffs.ToListAsync());
        }

        // GET: Tariffs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tariff = await _context.Tariffs
                .Include(t => t.TariffPackages)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (tariff == null) return NotFound();

            return View(tariff);
        }

        // GET: Tariffs/Create
        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tariffs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create(Tariff tariff)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tariff);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тариф успешно создан";
                return RedirectToAction(nameof(Index));
            }
            return View(tariff);
        }

        // GET: Tariffs/Edit/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tariff = await _context.Tariffs.FindAsync(id);
            if (tariff == null) return NotFound();
            return View(tariff);
        }

        // POST: Tariffs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id, Tariff tariff)
        {
            if (id != tariff.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tariff);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Тариф сохранен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TariffExists(tariff.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tariff);
        }

        // GET: Tariffs/Delete/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tariff = await _context.Tariffs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tariff == null) return NotFound();

            return View(tariff);
        }

        // POST: Tariffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tariff = await _context.Tariffs.FindAsync(id);
            if (tariff != null)
            {
                _context.Tariffs.Remove(tariff);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тариф удален";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TariffExists(int id)
        {
            return _context.Tariffs.Any(e => e.Id == id);
        }
    }
}
