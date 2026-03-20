using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;
using ComputerClub.Models;

namespace ComputerClub.Controllers
{
    [Authorize]
    public class TariffPackagesController : Controller
    {
        private readonly AppDbContext _context;

        public TariffPackagesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TariffPackages
        public async Task<IActionResult> Index(string sortOrder, string searchString, int? tariffFilter)
        {
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "price" ? "price_desc" : "price";
            ViewData["DurationSortParm"] = sortOrder == "duration" ? "duration_desc" : "duration";
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentTariffFilter"] = tariffFilter;

            ViewData["TariffId"] = new SelectList(_context.Tariffs, "Id", "Name");

            var packages = _context.TariffPackages.Include(t => t.Tariff).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                packages = packages.Where(p => p.Name.Contains(searchString));
            }

            if (tariffFilter.HasValue)
            {
                packages = packages.Where(p => p.TariffId == tariffFilter.Value);
            }

            switch (sortOrder)
            {
                case "name_desc":
                    packages = packages.OrderByDescending(p => p.Name);
                    break;
                case "price":
                    packages = packages.OrderBy(p => p.FixedPrice);
                    break;
                case "price_desc":
                    packages = packages.OrderByDescending(p => p.FixedPrice);
                    break;
                case "duration":
                    packages = packages.OrderBy(p => p.DurationHours);
                    break;
                case "duration_desc":
                    packages = packages.OrderByDescending(p => p.DurationHours);
                    break;
                default:
                    packages = packages.OrderBy(p => p.Name);
                    break;
            }

            return View(await packages.ToListAsync());
        }

        // GET: TariffPackages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var package = await _context.TariffPackages
                .Include(t => t.Tariff)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (package == null) return NotFound();

            return View(package);
        }

        // GET: TariffPackages/Create
        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            ViewData["TariffId"] = new SelectList(_context.Tariffs, "Id", "Name");
            return View();
        }

        // POST: TariffPackages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create(TariffPackage tariffPackage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tariffPackage);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Пакет успешно создан";
                return RedirectToAction(nameof(Index));
            }
            ViewData["TariffId"] = new SelectList(_context.Tariffs, "Id", "Name", tariffPackage.TariffId);
            return View(tariffPackage);
        }

        // GET: TariffPackages/Edit/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tariffPackage = await _context.TariffPackages.FindAsync(id);
            if (tariffPackage == null) return NotFound();
            
            ViewData["TariffId"] = new SelectList(_context.Tariffs, "Id", "Name", tariffPackage.TariffId);
            return View(tariffPackage);
        }

        // POST: TariffPackages/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id, TariffPackage tariffPackage)
        {
            if (id != tariffPackage.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tariffPackage);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Пакет сохранен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TariffPackageExists(tariffPackage.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TariffId"] = new SelectList(_context.Tariffs, "Id", "Name", tariffPackage.TariffId);
            return View(tariffPackage);
        }

        // GET: TariffPackages/Delete/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tariffPackage = await _context.TariffPackages
                .Include(t => t.Tariff)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (tariffPackage == null) return NotFound();

            return View(tariffPackage);
        }

        // POST: TariffPackages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tariffPackage = await _context.TariffPackages.FindAsync(id);
            if (tariffPackage != null)
            {
                _context.TariffPackages.Remove(tariffPackage);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Пакет удален";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TariffPackageExists(int id)
        {
            return _context.TariffPackages.Any(e => e.Id == id);
        }
    }
}
