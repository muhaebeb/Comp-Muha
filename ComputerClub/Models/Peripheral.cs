using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models;

// периферия компьютера (монитор, клавиатура, мышь и тп)
public class Peripheral
{
    public int Id { get; set; }

    // ссылка на компьютер
    [Required]
    public int ComputerId { get; set; }
    public Computer? Computer { get; set; }

    // тип периферии: monitor, keyboard, mouse, headset
    [Required(ErrorMessage = "Укажите тип периферии")]
    public string Type { get; set; } = "";

    // название (например "LG 27UL500")
    [Required(ErrorMessage = "Введите название")]
    public string Name { get; set; } = "";

    // описание
    public string? Description { get; set; }
}
