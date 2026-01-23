using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите номер телефона")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль")]
    public string PasswordHash { get; set; } = "";

    public string? Name { get; set; }

    public decimal Balance { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Список всех бронирований пользователя
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();
}