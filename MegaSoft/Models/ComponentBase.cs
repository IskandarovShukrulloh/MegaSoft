using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MegaSoft.Models
{
    public abstract class ComponentBase
    {
        // 🔑 Основной ключ
        [Key]
        public int Id { get; set; }

        // 🏷️ Имя продукта
        [Required]
        [StringLength(100, MinimumLength = 5)]
        [Display(Name = "Название продукта")]
        public string? Name { get; set; }

        // 💰 Цена
        [Range(1, 100000)]
        [DataType(DataType.Currency)] // Указывает, что это денежный тип
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        // 🖼️ Путь к изображению
        // Путь не является обязательным, если есть изображение по умолчанию
        [Display(Name = "Путь к изображению")]
        [StringLength(255)]
        public string? ImagePath { get; set; }

        // 📦 Количество на складе
        [Required]
        [Range(0, 10000)]
        [Display(Name = "Количество на складе")]
        public int Quantity { get; set; }

        // 🏭 FK производителя
        [Display(Name = "ID Производителя")]
        public int ProducerId { get; set; }
        public Producer? Producer { get; set; }
    }
}
