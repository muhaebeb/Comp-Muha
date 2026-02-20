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

    // статус: free, busy, reserved, disabled
    public string Status { get; set; } = "free";

    // активен ли компьютер
    public bool IsActive { get; set; } = true;

    // координаты на карте (для будущей интерактивной карты)
    public int? PositionX { get; set; }
    public int? PositionY { get; set; }

    // список всех бронирований этого компьютера
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    // список периферии компьютера
    public List<Peripheral> Peripherals { get; set; } = new List<Peripheral>();
}