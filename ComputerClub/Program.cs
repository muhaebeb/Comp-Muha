using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using ComputerClub.Data;


var builder = WebApplication.CreateBuilder(args);

// подключаем mvc
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ComputerClub.Filters.GlobalExceptionFilter>();
});

// подключение базы данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// настройка авторизации через cookie и google
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    })
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Google:ClientId"]!;
        options.ClientSecret = builder.Configuration["Google:ClientSecret"]!;
    });

var app = builder.Build();

// создаём админа и заполняем базу при первом запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // если нет ни одного админа — создаём
    if (!db.Users.Any(u => u.Role == "admin"))
    {
        var existing = db.Users.FirstOrDefault(u => u.Phone == "admin");
        if (existing != null)
        {
            existing.Role = "admin";
            existing.PasswordHash = Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes("admin123")));
        }
        else
        {
            var admin = new ComputerClub.Models.User
            {
                Phone = "admin",
                Name = "Администратор",
                Role = "admin",
                Balance = 50000,
                PasswordHash = Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes("admin123"))),
                CreatedAt = DateTime.Now.AddDays(-30)
            };
            db.Users.Add(admin);
        }
        db.SaveChanges();
    }

    // заполняем базу тестовыми данными если пусто
    if (!db.Computers.Any())
    {
        // хеш пароля "123456"
        var passHash = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes("123456")));

        // --- пользователи ---
        var users = new List<ComputerClub.Models.User>
        {
            new() { Phone = "+7 900 111-22-33", Name = "Алексей Иванов", Role = "user", Balance = 3500, PasswordHash = passHash, CreatedAt = DateTime.Now.AddDays(-25) },
            new() { Phone = "+7 900 222-33-44", Name = "Мария Петрова", Role = "user", Balance = 1200, PasswordHash = passHash, CreatedAt = DateTime.Now.AddDays(-20) },
            new() { Phone = "+7 900 333-44-55", Name = "Дмитрий Сидоров", Role = "user", Balance = 7800, PasswordHash = passHash, CreatedAt = DateTime.Now.AddDays(-15) },
            new() { Phone = "+7 900 444-55-66", Name = "Анна Козлова", Role = "user", Balance = 500, PasswordHash = passHash, CreatedAt = DateTime.Now.AddDays(-10) },
            new() { Phone = "+7 900 555-66-77", Name = "Кирилл Морозов", Role = "user", Balance = 4200, PasswordHash = passHash, CreatedAt = DateTime.Now.AddDays(-5) },
        };
        db.Users.AddRange(users);
        db.SaveChanges();

        // --- компьютеры ---
        var computers = new List<ComputerClub.Models.Computer>
        {
            new() { Name = "PC-01 (RTX 4090)", Description = "Топовый игровой ПК: Intel Core i9-13900K, 64GB DDR5, RTX 4090, 2TB NVMe SSD", HourlyRate = 250, Status = "free", IsActive = true },
            new() { Name = "PC-02 (RTX 4090)", Description = "Топовый игровой ПК: Intel Core i9-13900K, 64GB DDR5, RTX 4090, 2TB NVMe SSD", HourlyRate = 250, Status = "free", IsActive = true },
            new() { Name = "PC-03 (RTX 4070 Ti)", Description = "Игровой ПК: Intel Core i7-13700K, 32GB DDR5, RTX 4070 Ti, 1TB NVMe SSD", HourlyRate = 180, Status = "free", IsActive = true },
            new() { Name = "PC-04 (RTX 4070 Ti)", Description = "Игровой ПК: Intel Core i7-13700K, 32GB DDR5, RTX 4070 Ti, 1TB NVMe SSD", HourlyRate = 180, Status = "free", IsActive = true },
            new() { Name = "PC-05 (RTX 4060)", Description = "Средний ПК: Intel Core i5-13600K, 32GB DDR5, RTX 4060, 1TB NVMe SSD", HourlyRate = 120, Status = "free", IsActive = true },
            new() { Name = "PC-06 (RTX 4060)", Description = "Средний ПК: Intel Core i5-13600K, 32GB DDR5, RTX 4060, 1TB NVMe SSD", HourlyRate = 120, Status = "free", IsActive = true },
            new() { Name = "PC-07 (RTX 4060)", Description = "Средний ПК: AMD Ryzen 5 7600X, 16GB DDR5, RTX 4060, 512GB NVMe SSD", HourlyRate = 100, Status = "free", IsActive = true },
            new() { Name = "PC-08 (RTX 3060)", Description = "Бюджетный ПК: AMD Ryzen 5 5600X, 16GB DDR4, RTX 3060, 512GB NVMe SSD", HourlyRate = 80, Status = "free", IsActive = true },
            new() { Name = "PC-09 (RTX 3060)", Description = "Бюджетный ПК: AMD Ryzen 5 5600X, 16GB DDR4, RTX 3060, 512GB NVMe SSD", HourlyRate = 80, Status = "free", IsActive = true },
            new() { Name = "PC-10 (GTX 1660S)", Description = "Эконом ПК: Intel Core i3-12100F, 16GB DDR4, GTX 1660 Super, 256GB SSD", HourlyRate = 60, Status = "free", IsActive = true },
        };
        db.Computers.AddRange(computers);
        db.SaveChanges();

        // --- периферия для каждого компьютера ---
        var peripherals = new List<ComputerClub.Models.Peripheral>();

        // PC-01 (топ)
        peripherals.Add(new() { ComputerId = computers[0].Id, Type = "monitor", Name = "ASUS ROG Swift PG27AQN", Description = "27\", 2560x1440, 360Hz, IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[0].Id, Type = "keyboard", Name = "Corsair K100 RGB", Description = "Механическая, Cherry MX Speed, RGB подсветка" });
        peripherals.Add(new() { ComputerId = computers[0].Id, Type = "mouse", Name = "Logitech G Pro X Superlight 2", Description = "Беспроводная, 32000 DPI, 60г" });
        peripherals.Add(new() { ComputerId = computers[0].Id, Type = "headset", Name = "HyperX Cloud III Wireless", Description = "Беспроводные, 7.1, микрофон с шумоподавлением" });

        // PC-02 (топ)
        peripherals.Add(new() { ComputerId = computers[1].Id, Type = "monitor", Name = "Samsung Odyssey Neo G7 32\"", Description = "32\", 3840x2160, 165Hz, Mini LED, 1ms" });
        peripherals.Add(new() { ComputerId = computers[1].Id, Type = "keyboard", Name = "Razer Huntsman V3 Pro", Description = "Аналоговые оптические переключатели, RGB" });
        peripherals.Add(new() { ComputerId = computers[1].Id, Type = "mouse", Name = "Razer DeathAdder V3 Pro", Description = "Беспроводная, 30000 DPI, 63г" });
        peripherals.Add(new() { ComputerId = computers[1].Id, Type = "headset", Name = "SteelSeries Arctis Nova Pro", Description = "Проводные, Hi-Res Audio, ANC" });

        // PC-03 (игровой)
        peripherals.Add(new() { ComputerId = computers[2].Id, Type = "monitor", Name = "LG 27GP850-B", Description = "27\", 2560x1440, 180Hz, Nano IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[2].Id, Type = "keyboard", Name = "Logitech G Pro X TKL", Description = "Механическая TKL, GX Brown, RGB" });
        peripherals.Add(new() { ComputerId = computers[2].Id, Type = "mouse", Name = "Logitech G502 X Plus", Description = "Беспроводная, 25600 DPI, 106г" });
        peripherals.Add(new() { ComputerId = computers[2].Id, Type = "headset", Name = "Logitech G PRO X 2", Description = "Беспроводные, 7.1, кастомные драйверы 50мм" });

        // PC-04 (игровой)
        peripherals.Add(new() { ComputerId = computers[3].Id, Type = "monitor", Name = "ASUS TUF Gaming VG27AQ1A", Description = "27\", 2560x1440, 170Hz, IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[3].Id, Type = "keyboard", Name = "HyperX Alloy Origins Core", Description = "Механическая TKL, Red переключатели, RGB" });
        peripherals.Add(new() { ComputerId = computers[3].Id, Type = "mouse", Name = "SteelSeries Rival 600", Description = "Проводная, 12000 DPI, 96г" });
        peripherals.Add(new() { ComputerId = computers[3].Id, Type = "headset", Name = "Razer Kraken V3", Description = "Проводные, 7.1, THX Spatial Audio" });

        // PC-05 (средний)
        peripherals.Add(new() { ComputerId = computers[4].Id, Type = "monitor", Name = "AOC 24G2SP", Description = "24\", 1920x1080, 165Hz, IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[4].Id, Type = "keyboard", Name = "A4Tech Bloody B820R", Description = "Механическая, LK Libra Orange, RGB" });
        peripherals.Add(new() { ComputerId = computers[4].Id, Type = "mouse", Name = "Logitech G305", Description = "Беспроводная, 12000 DPI, 99г" });
        peripherals.Add(new() { ComputerId = computers[4].Id, Type = "headset", Name = "HyperX Cloud Stinger 2", Description = "Проводные, 7.1, лёгкие 275г" });

        // PC-06 (средний)
        peripherals.Add(new() { ComputerId = computers[5].Id, Type = "monitor", Name = "BenQ MOBIUZ EX2510S", Description = "25\", 1920x1080, 165Hz, IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[5].Id, Type = "keyboard", Name = "Corsair K55 RGB Pro", Description = "Мембранная, 6 макро-клавиш, RGB" });
        peripherals.Add(new() { ComputerId = computers[5].Id, Type = "mouse", Name = "Razer Viper Mini", Description = "Проводная, 8500 DPI, 61г" });
        peripherals.Add(new() { ComputerId = computers[5].Id, Type = "headset", Name = "JBL Quantum 300", Description = "Проводные, JBL QuantumSURROUND" });

        // PC-07 (средний)
        peripherals.Add(new() { ComputerId = computers[6].Id, Type = "monitor", Name = "MSI Optix G242", Description = "24\", 1920x1080, 144Hz, IPS, 1ms" });
        peripherals.Add(new() { ComputerId = computers[6].Id, Type = "keyboard", Name = "Logitech G213 Prodigy", Description = "Мембранная, Mech-Dome, RGB" });
        peripherals.Add(new() { ComputerId = computers[6].Id, Type = "mouse", Name = "SteelSeries Rival 3", Description = "Проводная, 8500 DPI, 77г" });
        peripherals.Add(new() { ComputerId = computers[6].Id, Type = "headset", Name = "SteelSeries Arctis 1", Description = "Проводные, съёмный микрофон" });

        // PC-08 (бюджетный)
        peripherals.Add(new() { ComputerId = computers[7].Id, Type = "monitor", Name = "ViewSonic VX2418-P-MHD", Description = "24\", 1920x1080, 165Hz, VA, 1ms" });
        peripherals.Add(new() { ComputerId = computers[7].Id, Type = "keyboard", Name = "Defender Reborn GK-165DL", Description = "Механическая, Outemu Blue, RGB" });
        peripherals.Add(new() { ComputerId = computers[7].Id, Type = "mouse", Name = "A4Tech X7 X-710BK", Description = "Проводная, 2000 DPI, 118г" });
        peripherals.Add(new() { ComputerId = computers[7].Id, Type = "headset", Name = "A4Tech Bloody G530", Description = "Проводные, 7.1, микрофон" });

        // PC-09 (бюджетный)
        peripherals.Add(new() { ComputerId = computers[8].Id, Type = "monitor", Name = "Philips 242E1GAJ", Description = "24\", 1920x1080, 144Hz, VA, 1ms" });
        peripherals.Add(new() { ComputerId = computers[8].Id, Type = "keyboard", Name = "SVEN KB-G9400", Description = "Механическая, Blue переключатели, RGB" });
        peripherals.Add(new() { ComputerId = computers[8].Id, Type = "mouse", Name = "SVEN RX-G970", Description = "Проводная, 6400 DPI, RGB" });
        peripherals.Add(new() { ComputerId = computers[8].Id, Type = "headset", Name = "SVEN AP-G888MV", Description = "Проводные, микрофон, 7.1" });

        // PC-10 (эконом)
        peripherals.Add(new() { ComputerId = computers[9].Id, Type = "monitor", Name = "AOC 22B2H", Description = "22\", 1920x1080, 75Hz, VA" });
        peripherals.Add(new() { ComputerId = computers[9].Id, Type = "keyboard", Name = "Logitech K120", Description = "Мембранная, стандартная, проводная" });
        peripherals.Add(new() { ComputerId = computers[9].Id, Type = "mouse", Name = "Logitech G102", Description = "Проводная, 8000 DPI, 85г" });
        peripherals.Add(new() { ComputerId = computers[9].Id, Type = "headset", Name = "Defender Gryphon 750", Description = "Проводные, микрофон, регулировка громкости" });

        db.Peripherals.AddRange(peripherals);
        db.SaveChanges();

        // --- платежи (пополнения) ---
        var payments = new List<ComputerClub.Models.Payment>
        {
            new() { UserId = users[0].Id, Amount = 5000, Type = "topup", Description = "Пополнение баланса на 5000 ₽", CreatedAt = DateTime.Now.AddDays(-24) },
            new() { UserId = users[1].Id, Amount = 2000, Type = "topup", Description = "Пополнение баланса на 2000 ₽", CreatedAt = DateTime.Now.AddDays(-19) },
            new() { UserId = users[2].Id, Amount = 10000, Type = "topup", Description = "Пополнение баланса на 10000 ₽", CreatedAt = DateTime.Now.AddDays(-14) },
            new() { UserId = users[3].Id, Amount = 1000, Type = "topup", Description = "Пополнение баланса на 1000 ₽", CreatedAt = DateTime.Now.AddDays(-9) },
            new() { UserId = users[4].Id, Amount = 5000, Type = "topup", Description = "Пополнение баланса на 5000 ₽", CreatedAt = DateTime.Now.AddDays(-4) },
            new() { UserId = users[0].Id, Amount = 1500, Type = "payment", Description = "Оплата бронирования (PC-01)", CreatedAt = DateTime.Now.AddDays(-22) },
            new() { UserId = users[1].Id, Amount = 800, Type = "payment", Description = "Оплата бронирования (PC-05)", CreatedAt = DateTime.Now.AddDays(-17) },
            new() { UserId = users[2].Id, Amount = 2200, Type = "payment", Description = "Оплата бронирования (PC-02)", CreatedAt = DateTime.Now.AddDays(-12) },
            new() { UserId = users[3].Id, Amount = 500, Type = "payment", Description = "Оплата бронирования (PC-08)", CreatedAt = DateTime.Now.AddDays(-7) },
            new() { UserId = users[4].Id, Amount = 800, Type = "payment", Description = "Оплата бронирования (PC-06)", CreatedAt = DateTime.Now.AddDays(-2) },
        };
        db.Payments.AddRange(payments);
        db.SaveChanges();

        // --- бронирования ---
        var reservations = new List<ComputerClub.Models.Reservation>
        {
            new() { UserId = users[0].Id, ComputerId = computers[0].Id, StartTime = DateTime.Now.AddDays(-22).AddHours(10), EndTime = DateTime.Now.AddDays(-22).AddHours(16), TotalPrice = 1500, Status = "completed", CreatedAt = DateTime.Now.AddDays(-22) },
            new() { UserId = users[1].Id, ComputerId = computers[4].Id, StartTime = DateTime.Now.AddDays(-17).AddHours(14), EndTime = DateTime.Now.AddDays(-17).AddHours(20), TotalPrice = 720, Status = "completed", CreatedAt = DateTime.Now.AddDays(-17) },
            new() { UserId = users[2].Id, ComputerId = computers[1].Id, StartTime = DateTime.Now.AddDays(-12).AddHours(12), EndTime = DateTime.Now.AddDays(-12).AddHours(20), TotalPrice = 2000, Status = "completed", CreatedAt = DateTime.Now.AddDays(-12) },
            new() { UserId = users[3].Id, ComputerId = computers[7].Id, StartTime = DateTime.Now.AddDays(-7).AddHours(16), EndTime = DateTime.Now.AddDays(-7).AddHours(22), TotalPrice = 480, Status = "completed", CreatedAt = DateTime.Now.AddDays(-7) },
            new() { UserId = users[4].Id, ComputerId = computers[5].Id, StartTime = DateTime.Now.AddDays(-2).AddHours(10), EndTime = DateTime.Now.AddDays(-2).AddHours(17), TotalPrice = 840, Status = "completed", CreatedAt = DateTime.Now.AddDays(-2) },
            new() { UserId = users[0].Id, ComputerId = computers[2].Id, StartTime = DateTime.Now.AddHours(2), EndTime = DateTime.Now.AddHours(6), TotalPrice = 720, Status = "created", CreatedAt = DateTime.Now },
            new() { UserId = users[2].Id, ComputerId = computers[0].Id, StartTime = DateTime.Now.AddDays(1).AddHours(10), EndTime = DateTime.Now.AddDays(1).AddHours(14), TotalPrice = 1000, Status = "created", CreatedAt = DateTime.Now },
        };
        db.Reservations.AddRange(reservations);
        db.SaveChanges();
    }
    // заполняем базу тестовыми тарифами если пусто
    if (!db.Tariffs.Any())
    {
        var tariffs = new List<ComputerClub.Models.Tariff>
        {
            new() { Name = "Основной", Description = "Стандартный поминутный тариф" },
            new() { Name = "VIP", Description = "Тариф для VIP-зоны с комфортными креслами" }
        };
        db.Tariffs.AddRange(tariffs);
        db.SaveChanges();

        var packages = new List<ComputerClub.Models.TariffPackage>
        {
            new() { TariffId = tariffs[0].Id, Name = "Пакет 3 часа", DurationHours = 3, FixedPrice = 300 },
            new() { TariffId = tariffs[0].Id, Name = "Пакет 5 часов", DurationHours = 5, FixedPrice = 450 },
            new() { TariffId = tariffs[0].Id, Name = "Ночной (22:00 - 08:00)", DurationHours = 10, FixedPrice = 600 },
            new() { TariffId = tariffs[1].Id, Name = "VIP 3 часа", DurationHours = 3, FixedPrice = 500 },
            new() { TariffId = tariffs[1].Id, Name = "VIP Ночной", DurationHours = 10, FixedPrice = 1000 }
        };
        db.TariffPackages.AddRange(packages);
        db.SaveChanges();
    }
}

// настройка обработки ошибок
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error?statusCode=500");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");
app.UseRouting();

// сначала аутентификация, потом авторизация
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();