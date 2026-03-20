using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerClub.Models
{
    public class TariffPackage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Выберите тариф")]
        [Display(Name = "Тариф")]
        public int TariffId { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите название пакета")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Длина от 2 до 100 символов")]
        [Display(Name = "Название пакета")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Укажите длительность пакета (в часах)")]
        [Range(1, 48, ErrorMessage = "Длительность от 1 до 48 часов")]
        [Display(Name = "Длительность (часов)")]
        public int DurationHours { get; set; }

        [Required(ErrorMessage = "Укажите цену пакета")]
        [Range(0, 100000, ErrorMessage = "Цена не может быть отрицательной")]
        [Display(Name = "Фиксированная цена")]
        public decimal FixedPrice { get; set; }

        [ForeignKey("TariffId")]
        [Display(Name = "Тариф")]
        public Tariff? Tariff { get; set; }
        
        // Navigation for reservations using this package
        public ICollection<Reservation>? Reservations { get; set; }
    }
}
