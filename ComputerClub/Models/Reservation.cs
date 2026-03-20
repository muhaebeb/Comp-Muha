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

    [Display(Name = "Пакет тарифа (Опционально)")]
    public int? TariffPackageId { get; set; }
    public TariffPackage? TariffPackage { get; set; }

    [Required(ErrorMessage = "Введите время начала")]
    [Display(Name = "Время начала")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Введите время окончания")]
    [Display(Name = "Время окончания")]
    public DateTime EndTime { get; set; }

    // фактическое время окончания (заполняется после сеанса)
    [Display(Name = "Факт. окончание")]
    public DateTime? ActualEndTime { get; set; }

    // общая стоимость
    [Display(Name = "Итоговая стоимость")]
    [Range(0, 100000, ErrorMessage = "Некорректная стоимость")]
    public decimal TotalPrice { get; set; }

    // статус: created, active, completed, cancelled
    [Display(Name = "Статус")]
    [StringLength(20)]
    public string Status { get; set; } = "created";

    // дата создания брони
    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}