using System.ComponentModel.DataAnnotations;

namespace ComputerClub.Models
{
    public class Tariff
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите название тарифа")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Длина от 2 до 50 символов")]
        [Display(Name = "Название тарифа")]
        public string Name { get; set; }

        [StringLength(200, ErrorMessage = "Не более 200 символов")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        // Navigation property
        public ICollection<TariffPackage>? TariffPackages { get; set; }
    }
}
