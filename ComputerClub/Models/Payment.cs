using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

// модель для хранения истории платежей
public class Payment
{
    public int Id { get; set; }

    // ссылка на пользователя
    [Required]
    public int UserId { get; set; }
    public User? User { get; set; }

    // сумма операции
    [Required]
    [Range(0.01, 10000000, ErrorMessage = "Некорректная сумма")]
    [Display(Name = "Сумма")]
    public decimal Amount { get; set; }

    // тип: "topup" (пополнение) или "payment" (оплата бронирования)
    [Required]
    [StringLength(20)]
    [Display(Name = "Тип операции")]
    public string Type { get; set; } = "topup";

    // описание операции
    [StringLength(255, ErrorMessage = "Максимум 255 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    // дата операции
    [Display(Name = "Дата")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
