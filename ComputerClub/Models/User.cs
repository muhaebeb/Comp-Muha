using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите номер телефона")]
    [StringLength(20, ErrorMessage = "Слишком длинный номер")]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(255)]
    [Display(Name = "Пароль (хэш)")]
    public string PasswordHash { get; set; } = "";

    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    [Display(Name = "Имя")]
    public string? Name { get; set; }

    // роль пользователя: "user" или "admin"
    public string Role { get; set; } = "user";

    [Range(0, 1000000, ErrorMessage = "Некорректный баланс")]
    [Display(Name = "Баланс")]
    public decimal Balance { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // список всех бронирований пользователя
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    // история платежей
    public List<Payment> Payments { get; set; } = new List<Payment>();
}