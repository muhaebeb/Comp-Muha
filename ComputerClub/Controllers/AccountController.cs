using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerClub.Data;
using ComputerClub.Models;

namespace ComputerClub.Controllers
{
    // контроллер для входа, регистрации и выхода
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // показать форму регистрации
        public IActionResult Register()
        {
            return View();
        }

        // обработать регистрацию
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string phone, string password, string? name)
        {
            // проверяем, не занят ли телефон
            if (await _context.Users.AnyAsync(u => u.Phone == phone))
            {
                ModelState.AddModelError("", "Пользователь с таким телефоном уже существует");
                return View();
            }

            // создаём нового пользователя
            var user = new User
            {
                Phone = phone,
                PasswordHash = BCryptSimple(password),
                Name = name,
                Role = "user",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // сразу авторизуем после регистрации
            await SignInUser(user);

            return RedirectToAction("Index", "Home");
        }

        // показать форму входа
        public IActionResult Login()
        {
            return View();
        }

        // обработать вход
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string phone, string password)
        {
            // ищем пользователя по телефону
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);

            if (user == null || !VerifyPassword(password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Неверный телефон или пароль");
                return View();
            }

            // авторизуем пользователя
            await SignInUser(user);

            return RedirectToAction("Index", "Home");
        }

        // перенаправить на вход через гугл
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleCallback")
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        // обработать ответ от гугла
        public async Task<IActionResult> GoogleCallback()
        {
            // получаем данные от гугла
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded)
                return RedirectToAction("Login");

            // достаём email и имя
            var email = result.Principal?.FindFirstValue(ClaimTypes.Email) ?? "";
            var name = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? "";

            // ищем пользователя по email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == email);

            if (user == null)
            {
                // если нет — создаём нового
                var role = email == "kolyagrig789@gmail.com" ? "admin" : "user";
                user = new User
                {
                    Phone = email,
                    PasswordHash = "",
                    Name = name,
                    Role = role,
                    CreatedAt = DateTime.Now
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else if (email == "kolyagrig789@gmail.com" && user.Role != "admin")
            {
                // обновляем роль для существующего пользователя
                user.Role = "admin";
                await _context.SaveChangesAsync();
            }

            // авторизуем пользователя
            await SignInUser(user);

            return RedirectToAction("Index", "Home");
        }

        // профиль пользователя
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .Include(u => u.Reservations)
                    .ThenInclude(r => r.Computer)
                .Include(u => u.Payments)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            return View(user);
        }

        // пополнить баланс
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> TopUp(decimal amount)
        {
            if (amount <= 0)
            {
                TempData["Error"] = "Сумма должна быть больше 0";
                return RedirectToAction("Profile");
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            // пополняем баланс
            user.Balance += amount;

            // записываем в историю платежей
            var payment = new Payment
            {
                UserId = userId,
                Amount = amount,
                Type = "topup",
                Description = $"Пополнение баланса на {amount} ₽",
                CreatedAt = DateTime.Now
            };
            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Баланс пополнен на {amount} ₽";
            return RedirectToAction("Profile");
        }

        // выход из аккаунта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // авторизация пользователя через cookie
        private async Task SignInUser(User user)
        {
            // данные пользователя для cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name ?? user.Phone),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        // хеширование пароля
        private string BCryptSimple(string password)
        {
            // используем sha256
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // проверка пароля
        private bool VerifyPassword(string password, string hash)
        {
            return BCryptSimple(password) == hash;
        }
    }
}
