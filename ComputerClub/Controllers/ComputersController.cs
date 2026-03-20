using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;
using ComputerClub.Models;

namespace ComputerClub.Controllers
{
    // контроллер для работы с компьютерами
    public class ComputersController : Controller
    {
        private readonly AppDbContext _context;

        public ComputersController(AppDbContext context)
        {
            _context = context;
        }

        // показать список всех компьютеров
        public async Task<IActionResult> Index(string? searchString, string? statusFilter, string? sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatus"] = statusFilter;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["CurrentSort"] = sortOrder;

            var computers = from c in _context.Computers
                            select c;

            // Поиск
            if (!String.IsNullOrEmpty(searchString))
            {
                computers = computers.Where(c => c.Name.Contains(searchString) 
                                              || c.Description != null && c.Description.Contains(searchString));
            }

            // Фильтрация
            if (!String.IsNullOrEmpty(statusFilter))
            {
                computers = computers.Where(c => c.Status == statusFilter);
            }

            // Сортировка
            switch (sortOrder)
            {
                case "name_desc":
                    computers = computers.OrderByDescending(c => c.Name);
                    break;
                case "Price":
                    computers = computers.OrderBy(c => c.HourlyRate);
                    break;
                case "price_desc":
                    computers = computers.OrderByDescending(c => c.HourlyRate);
                    break;
                default:
                    computers = computers.OrderBy(c => c.Name);
                    break;
            }

            return View(await computers.ToListAsync());
        }

        // подробности о компьютере
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var computer = await _context.Computers
                .Include(c => c.Reservations) // загружаем связанные бронирования
                .FirstOrDefaultAsync(c => c.Id == id);

            if (computer == null) return NotFound();

            return View(computer);
        }

        // форма создания компьютера (только для админа)
        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            return View();
        }

        // сохранить новый компьютер в базу
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([Bind("Name,Description,HourlyRate,Status,IsActive")] Computer computer)
        {
            if (ModelState.IsValid)
            {
                _context.Computers.Add(computer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Компьютер успешно создан!";
                return RedirectToAction(nameof(Index));
            }
            return View(computer);
        }

        // форма редактирования компьютера
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var computer = await _context.Computers.FindAsync(id);
            if (computer == null) return NotFound();

            return View(computer);
        }

        // сохранить изменения компьютера
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,HourlyRate,Status,IsActive")] Computer computer)
        {
            if (id != computer.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(computer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Computers.Any(c => c.Id == id))
                        return NotFound();
                    else throw;
                }
                TempData["Success"] = "Компьютер успешно обновлён!";
                return RedirectToAction(nameof(Index));
            }
            return View(computer);
        }

        // страница подтверждения удаления
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var computer = await _context.Computers.FirstOrDefaultAsync(c => c.Id == id);
            if (computer == null) return NotFound();

            return View(computer);
        }

        // удалить компьютер из базы
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var computer = await _context.Computers.FindAsync(id);
            if (computer != null)
            {
                _context.Computers.Remove(computer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Компьютер удалён!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
