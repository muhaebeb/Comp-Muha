using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;

namespace ComputerClub.Controllers
{
    // админ-панель (только для админов)
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // главная страница админки со статистикой
        public async Task<IActionResult> Dashboard()
        {
            // считаем статистику
            ViewBag.UsersCount = await _context.Users.CountAsync();
            ViewBag.ComputersCount = await _context.Computers.CountAsync();
            ViewBag.ReservationsCount = await _context.Reservations.CountAsync();
            ViewBag.TotalRevenue = await _context.Payments
                .Where(p => p.Type == "topup")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // последние 10 платежей
            ViewBag.RecentPayments = await _context.Payments
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .ToListAsync();

            // все пользователи
            ViewBag.Users = await _context.Users
                .Include(u => u.Reservations)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View();
        }
    }
}
