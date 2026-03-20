using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

public class Computer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название компьютера")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "Максимум 500 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Введите стоимость за час")]
    [Range(1, 10000, ErrorMessage = "Стоимость должна быть от 1 до 10000")]
    [Display(Name = "Цена за час")]
    public decimal HourlyRate { get; set; }

    // статус: free, busy, reserved, disabled
    [Display(Name = "Статус")]
    public string Status { get; set; } = "free";

    // активен ли компьютер
    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    // координаты на карте (для будущей интерактивной карты)
    public int? PositionX { get; set; }
    public int? PositionY { get; set; }

    // список всех бронирований этого компьютера
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    // список периферии компьютера
    public List<Peripheral> Peripherals { get; set; } = new List<Peripheral>();
}