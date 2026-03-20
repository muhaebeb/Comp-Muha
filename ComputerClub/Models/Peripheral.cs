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
    [StringLength(50)]
    [Display(Name = "Тип")]
    public string Type { get; set; } = "";

    // название (например "LG 27UL500")
    [Required(ErrorMessage = "Введите название")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    // описание
    [StringLength(500, ErrorMessage = "Максимум 500 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }
}
