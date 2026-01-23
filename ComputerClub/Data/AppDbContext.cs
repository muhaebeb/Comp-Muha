using Microsoft.EntityFrameworkCore;
using ComputerClub.Models;

namespace ComputerClub.Data;

public class AppDbContext : DbContext
{
    // Конструктор для настройки подключения
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Таблица Пользователей
    public DbSet<User> Users { get; set; }

    // Таблица Компьютеров
    public DbSet<Computer> Computers { get; set; }

    // Таблица Бронирований
    public DbSet<Reservation> Reservations { get; set; }

    // Настройка связей между таблицами
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

     
        // Телефон должен быть уникальным
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Phone)
            .IsUnique();

        
        // Название компьютера должно быть уникальным
        modelBuilder.Entity<Computer>()
            .HasIndex(c => c.Name)
            .IsUnique();

      
        // Связь: User → Reservations (один-ко-многим)
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId);

        // Связь: Computer → Reservations (один-ко-многим)
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Computer)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ComputerId);

        // Проверка: время окончания должно быть позже времени начала
        modelBuilder.Entity<Reservation>()
            .ToTable(t => t.HasCheckConstraint("CK_TimeCheck", "EndTime > StartTime"));
    }
}