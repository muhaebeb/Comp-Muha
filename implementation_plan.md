# Лабораторная 3: Фильтры, валидация, сортировка, обработка ошибок, новые сущности

Добавляем поиск, фильтрацию, сортировку ко всем основным сущностям, усиливаем валидацию через Data Annotations, реализуем централизованную обработку ошибок, и создаём две новые сущности (Game, GameSession) со связями и полным CRUD.

---

## Proposed Changes

### 1. Новые сущности: Game и GameSession

#### [NEW] [Game.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/Game.cs)
- Модель игры (название, жанр, описание, год выпуска, минимальные требования)
- Data Annotations: `[Required]`, `[StringLength]`, `[Range]`
- Навигационное свойство: `List<GameSession>`

#### [NEW] [GameSession.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/GameSession.cs)
- Связующая сущность «Игровая сессия» — какой пользователь играл в какую игру на каком компьютере
- FK: [UserId](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/ReservationsController.cs#22-27), `GameId`, `ComputerId`
- Поля: `StartTime`, `EndTime`, `CreatedAt`
- Навигация: `User?`, `Game?`, `Computer?`

---

### 2. Обновление существующих моделей — усиление валидации

#### [MODIFY] [Computer.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/Computer.cs)
- Добавить `[StringLength(100)]` для `Name`, `[StringLength(500)]` для `Description`
- Добавить `[Display(Name = "...")]` для красивых подписей
- Добавить навигационное свойство `List<GameSession>`

#### [MODIFY] [User.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/User.cs)
- Добавить `[StringLength]` для `Phone`, `Name`, `PasswordHash`
- Добавить `[Range]` для `Balance`
- Добавить `[Display]` атрибуты
- Добавить навигационное свойство `List<GameSession>`

#### [MODIFY] [Reservation.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/Reservation.cs)
- Добавить `[Display]` атрибуты
- Добавить `[Range]` для `TotalPrice`

#### [MODIFY] [Payment.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/Payment.cs)
- Добавить `[Range]` для `Amount`
- Добавить `[StringLength]` для `Description`, `Type`
- Добавить `[Display]` атрибуты

#### [MODIFY] [Peripheral.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Models/Peripheral.cs)
- Добавить `[StringLength]` для `Type`, `Name`, `Description`
- Добавить `[Display]` атрибуты

---

### 3. DbContext — регистрация новых сущностей и связей

#### [MODIFY] [AppDbContext.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Data/AppDbContext.cs)
- Добавить `DbSet<Game>` и `DbSet<GameSession>`
- Связь: `Game → GameSession` (один-ко-многим)
- Связь: `User → GameSession` (один-ко-многим)
- Связь: `Computer → GameSession` (один-ко-многим)
- Уникальный индекс на `Game.Title`

---

### 4. Поиск, фильтрация, сортировка — контроллеры

#### [MODIFY] [ComputersController.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/ComputersController.cs)
- [Index(string? search, string? status, string? sortOrder)](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/ComputersController.cs#19-25) — поиск по имени, фильтрация по статусу, сортировка по цене/имени

#### [MODIFY] [ReservationsController.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/ReservationsController.cs)
- [Index(string? search, string? status, string? sortOrder)](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/ComputersController.cs#19-25) — поиск по имени компьютера/пользователя, фильтрация по статусу, сортировка по дате/цене

#### [NEW] [GamesController.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/GamesController.cs)
- Полный CRUD для Game (Create/Read/Update/Delete)
- Поиск по названию, фильтрация по жанру, сортировка по названию/году
- `[Authorize(Roles = "admin")]` для Create/Edit/Delete

#### [NEW] [GameSessionsController.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/GameSessionsController.cs)
- Полный CRUD для GameSession со связями
- Поиск, фильтрация по игре, сортировка по дате
- Обычный пользователь видит только свои сессии

---

### 5. Поиск, фильтрация, сортировка — views

#### [MODIFY] [Computers/Index.cshtml](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Views/Computers/Index.cshtml)
- Добавить форму поиска + фильтр по статусу + кнопки сортировки

#### [MODIFY] [Reservations/Index.cshtml](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Views/Reservations/Index.cshtml)
- Добавить форму поиска + фильтр по статусу + кнопки сортировки

#### [NEW] Views/Games/ — Index, Create, Edit, Delete, Details (5 файлов)
#### [NEW] Views/GameSessions/ — Index, Create, Edit, Delete, Details (5 файлов)

---

### 6. Централизованная обработка ошибок

#### [NEW] [GlobalExceptionFilter.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Filters/GlobalExceptionFilter.cs)
- `IExceptionFilter`, перехватывает все необработанные исключения
- Логирует ошибку через `ILogger`
- Устанавливает `TempData["Error"]` и редиректит на `/Home/Error`

#### [MODIFY] [Program.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Program.cs)
- Зарегистрировать `GlobalExceptionFilter` через `builder.Services.AddControllersWithViews(options => options.Filters.Add<>())`
- Добавить middleware `app.UseStatusCodePagesWithReExecute("/Home/Error/{0}")` для 404/500
- Добавить seed-данные для Game и GameSession

#### [MODIFY] [HomeController.cs](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/HomeController.cs)
- Добавить [Error(int? statusCode)](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Controllers/HomeController.cs#19-24) action для обработки кодов ошибок (404, 500)

#### [MODIFY] [Error.cshtml](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Views/Shared/Error.cshtml)
- Расширить для отображения понятных сообщений (404 / 500 / общая)

---

### 7. Навигация

#### [MODIFY] [_Layout.cshtml](file:///C:/Users/Muha/source/repos/Computer/ComputerClub/Views/Shared/_Layout.cshtml)
- Добавить ссылки «Игры» и «Игровые сессии» в навбар

---

## Verification Plan

### Автоматическая проверка
- `dotnet build` — проект должен собираться без ошибок

### Проверка в браузере
1. Запустить `dotnet run` и открыть приложение
2. **Компьютеры** → поиск, фильтрация по статусу, сортировка — убедиться что работает
3. **Игры** → CRUD, поиск по названию, фильтр по жанру, сортировка
4. **Игровые сессии** → CRUD, поиск, фильтр, сортировка
5. **Валидация** — попробовать создать компьютер/игру с пустыми полями или слишком длинным текстом
6. **Обработка ошибок** — открыть несуществующий URL `/asdkasdj` → должна показаться осмысленная ошибка 404
