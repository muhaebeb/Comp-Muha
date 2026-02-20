using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class Reservation
{
    public int Id { get; set; }

    // ссылка на пользователя
    [Required]
    public int UserId { get; set; }
    public User? User { get; set; }

    // ссылка на компьютер
    [Required]
    public int ComputerId { get; set; }
    public Computer? Computer { get; set; }

    [Required(ErrorMessage = "Введите время начала")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Введите время окончания")]
    public DateTime EndTime { get; set; }

    // фактическое время окончания (заполняется после сеанса)
    public DateTime? ActualEndTime { get; set; }

    // общая стоимость
    public decimal TotalPrice { get; set; }

    // статус: created, active, completed, cancelled
    public string Status { get; set; } = "created";

    // дата создания брони
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}