using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class Computer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название компьютера")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    [Required(ErrorMessage = "Введите стоимость за час")]
    [Range(1, 10000, ErrorMessage = "Стоимость должна быть от 1 до 10000")]
    public decimal HourlyRate { get; set; }

    // Статус: free, busy, reserved, disabled
    public string Status { get; set; } = "free";

    // Активен ли компьютер
    public bool IsActive { get; set; } = true;

    // Список всех бронирований этого компьютера
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();
}