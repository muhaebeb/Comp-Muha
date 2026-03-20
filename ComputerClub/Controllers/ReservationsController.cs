using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;
using ComputerClub.Models;

namespace ComputerClub.Controllers
{
    // контроллер для бронирований (только для авторизованных)
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // получить id текущего пользователя
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // проверка, админ ли пользователь
        private bool IsAdmin()
        {
            return User.IsInRole("admin");
        }

        // список бронирований (админ видит все, обычный — только свои)
        public async Task<IActionResult> Index(string? searchString, string? statusFilter, string? sortOrder)
        {
            var userId = GetCurrentUserId();

            var reservations = _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.User)
                .AsQueryable();

            // обычный пользователь видит только свои
            if (!IsAdmin())
            {
                reservations = reservations.Where(r => r.UserId == userId);
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatus"] = statusFilter;
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["CurrentSort"] = sortOrder;

            // Поиск (название ПК или телефон/имя юзера)
            if (!String.IsNullOrEmpty(searchString))
            {
                reservations = reservations.Where(r => 
                    (r.Computer != null && r.Computer.Name.Contains(searchString)) ||
                    (r.User != null && (
                        (r.User.Name != null && r.User.Name.Contains(searchString)) ||
                        r.User.Phone.Contains(searchString)
                    ))
                );
            }

            // Фильтрация
            if (!String.IsNullOrEmpty(statusFilter))
            {
                reservations = reservations.Where(r => r.Status == statusFilter);
            }

            // Сортировка
            switch (sortOrder)
            {
                case "date_desc":
                    reservations = reservations.OrderByDescending(r => r.StartTime);
                    break;
                case "Price":
                    reservations = reservations.OrderBy(r => r.TotalPrice);
                    break;
                case "price_desc":
                    reservations = reservations.OrderByDescending(r => r.TotalPrice);
                    break;
                default:
                    reservations = reservations.OrderBy(r => r.StartTime);
                    break;
            }

            return View(await reservations.ToListAsync());
        }

        // подробности бронирования
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            // проверка доступа
            if (!IsAdmin() && reservation.UserId != GetCurrentUserId())
                return Forbid();

            return View(reservation);
        }

        // форма создания бронирования
        public IActionResult Create()
        {
            // список компьютеров для выпадающего списка
            var computers = _context.Computers.Where(c => c.IsActive).ToList();
            ViewBag.Computers = new SelectList(computers, "Id", "Name");
            // передаем цены для JS калькулятора
            ViewBag.ComputerPrices = computers.ToDictionary(c => c.Id, c => c.HourlyRate);

            // список пакетов
            var packages = _context.TariffPackages.Include(p => p.Tariff).ToList();
            var packageList = packages.Select(p => new { Id = p.Id, Name = $"{p.Tariff?.Name} - {p.Name} ({p.DurationHours} ч, {p.FixedPrice} ₽)" }).ToList();
            ViewBag.Packages = new SelectList(packageList, "Id", "Name");
            ViewBag.PackageDetails = packages.ToDictionary(p => p.Id, p => new { p.DurationHours, p.FixedPrice });

            return View();
        }

        // сохранить новое бронирование
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ComputerId,StartTime,EndTime,TariffPackageId")] Reservation reservation)
        {
            // устанавливаем текущего пользователя
            reservation.UserId = GetCurrentUserId();
            reservation.Status = "created";
            reservation.CreatedAt = DateTime.Now;

            // считаем стоимость
            var computer = await _context.Computers.FindAsync(reservation.ComputerId);
            
            if (reservation.TariffPackageId.HasValue)
            {
                var package = await _context.TariffPackages.FindAsync(reservation.TariffPackageId.Value);
                if (package != null)
                {
                    reservation.EndTime = reservation.StartTime.AddHours(package.DurationHours);
                    reservation.TotalPrice = package.FixedPrice;
                }
            }
            else if (computer != null)
            {
                var hours = (decimal)(reservation.EndTime - reservation.StartTime).TotalHours;
                reservation.TotalPrice = Math.Round(hours * computer.HourlyRate, 2);
            }

            // убираем валидацию для навигационных свойств
            ModelState.Remove("User");
            ModelState.Remove("Computer");

            if (ModelState.IsValid)
            {
                // проверяем баланс пользователя
                var user = await _context.Users.FindAsync(reservation.UserId);
                if (user != null && user.Balance < reservation.TotalPrice)
                {
                    ModelState.AddModelError("", $"Недостаточно средств. Нужно {reservation.TotalPrice} ₽, на балансе {user.Balance} ₽");
                    ViewBag.Computers = new SelectList(
                        _context.Computers.Where(c => c.IsActive),
                        "Id", "Name");
                    return View(reservation);
                }

                // списываем баланс
                if (user != null)
                {
                    user.Balance -= reservation.TotalPrice;

                    // записываем в историю платежей
                    _context.Payments.Add(new ComputerClub.Models.Payment
                    {
                        UserId = user.Id,
                        Amount = reservation.TotalPrice,
                        Type = "payment",
                        Description = $"Оплата бронирования ({computer?.Name})",
                        CreatedAt = DateTime.Now
                    });
                }
                else
                {
                    ModelState.AddModelError("", "Пользователь не найден");
                    return View(reservation);
                }

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Бронирование успешно создано! Списано {reservation.TotalPrice} ₽";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Computers = new SelectList(
                _context.Computers.Where(c => c.IsActive),
                "Id", "Name");
            var packagesRe = _context.TariffPackages.Include(p => p.Tariff).ToList();
            var packageListRe = packagesRe.Select(p => new { Id = p.Id, Name = $"{p.Tariff?.Name} - {p.Name} ({p.DurationHours} ч, {p.FixedPrice} ₽)" }).ToList();
            ViewBag.Packages = new SelectList(packageListRe, "Id", "Name");
            
            return View(reservation);
        }

        // форма редактирования бронирования
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();

            // проверка доступа
            if (!IsAdmin() && reservation.UserId != GetCurrentUserId())
                return Forbid();

            ViewBag.Computers = new SelectList(
                _context.Computers.Where(c => c.IsActive),
                "Id", "Name", reservation.ComputerId);
            return View(reservation);
        }

        // сохранить изменения бронирования
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ComputerId,StartTime,EndTime,Status")] Reservation reservation)
        {
            if (id != reservation.Id) return BadRequest();

            // загружаем оригинал для проверки доступа
            var original = await _context.Reservations.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (original == null) return NotFound();

            if (!IsAdmin() && original.UserId != GetCurrentUserId())
                return Forbid();

            // сохраняем данные, которые не меняются
            reservation.UserId = original.UserId;
            reservation.CreatedAt = original.CreatedAt;

            // пересчитываем стоимость
            var computer = await _context.Computers.FindAsync(reservation.ComputerId);
            if (computer != null)
            {
                var hours = (decimal)(reservation.EndTime - reservation.StartTime).TotalHours;
                reservation.TotalPrice = Math.Round(hours * computer.HourlyRate, 2);
            }

            ModelState.Remove("User");
            ModelState.Remove("Computer");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Reservations.Any(r => r.Id == id))
                        return NotFound();
                    else throw;
                }
                TempData["Success"] = "Бронирование изменено!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Computers = new SelectList(
                _context.Computers.Where(c => c.IsActive),
                "Id", "Name", reservation.ComputerId);
            return View(reservation);
        }

        // подтверждение удаления
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Computer)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            if (!IsAdmin() && reservation.UserId != GetCurrentUserId())
                return Forbid();

            return View(reservation);
        }

        // удалить бронирование из базы
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation != null)
            {
                if (!IsAdmin() && reservation.UserId != GetCurrentUserId())
                    return Forbid();

                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Бронирование удалено!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
