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
        public async Task<IActionResult> Index()
        {
            var computers = await _context.Computers.ToListAsync();
            return View(computers);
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
