using Microsoft.EntityFrameworkCore;
using ComputerClub.Models;

namespace ComputerClub.Data;

public class AppDbContext : DbContext
{
    // конструктор для настройки подключения
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // таблица пользователей
    public DbSet<User> Users { get; set; }

    // таблица компьютеров
    public DbSet<Computer> Computers { get; set; }

    // таблица бронирований
    public DbSet<Reservation> Reservations { get; set; }

    // таблица платежей
    public DbSet<Payment> Payments { get; set; }

    // таблица периферии
    public DbSet<Peripheral> Peripherals { get; set; }

    // настройка связей между таблицами
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

     
        // телефон должен быть уникальным
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Phone)
            .IsUnique();

        
        // название компьютера должно быть уникальным
        modelBuilder.Entity<Computer>()
            .HasIndex(c => c.Name)
            .IsUnique();

      
        // связь: User → Reservations (один-ко-многим)
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId);

        // связь: Computer → Reservations (один-ко-многим)
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Computer)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ComputerId);

        // связь: User → Payments (один-ко-многим)
        modelBuilder.Entity<Payment>()
            .HasOne(p => p.User)
            .WithMany(u => u.Payments)
            .HasForeignKey(p => p.UserId);

        // связь: Computer → Peripherals (один-ко-многим)
        modelBuilder.Entity<Peripheral>()
            .HasOne(p => p.Computer)
            .WithMany(c => c.Peripherals)
            .HasForeignKey(p => p.ComputerId);

        // проверка: время окончания должно быть позже времени начала
        modelBuilder.Entity<Reservation>()
            .ToTable(t => t.HasCheckConstraint("CK_TimeCheck", "EndTime > StartTime"));
    }
}