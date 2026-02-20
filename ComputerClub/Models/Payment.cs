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
    public decimal Amount { get; set; }

    // тип: "topup" (пополнение) или "payment" (оплата бронирования)
    public string Type { get; set; } = "topup";

    // описание операции
    public string? Description { get; set; }

    // дата операции
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
