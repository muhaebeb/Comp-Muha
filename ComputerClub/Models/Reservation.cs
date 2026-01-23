using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class Reservation
{
    public int Id { get; set; }

    // Ссылка на пользователя
    [Required]
    public int UserId { get; set; }
    public User? User { get; set; }

    // Ссылка на компьютер
    [Required]
    public int ComputerId { get; set; }
    public Computer? Computer { get; set; }

    [Required(ErrorMessage = "Введите время начала")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Введите время окончания")]
    public DateTime EndTime { get; set; }

    // Фактическое время окончания (заполняется после сеанса)
    public DateTime? ActualEndTime { get; set; }

    // Общая стоимость
    public decimal TotalPrice { get; set; }

    // Статус: created, active, completed, cancelled
    public string Status { get; set; } = "created";

    // Дата создания брони
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}