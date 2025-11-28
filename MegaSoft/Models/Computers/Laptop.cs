using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MegaSoft.Models.Computers
{
    public class Laptop
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public string Name { get; set; } = null!;
        
        [Required]
        [StringLength(500, MinimumLength = 50)]
        public string Description { get; set; } = null!;

        // 💰 Цена
        [Range(1, 100000)]
        [DataType(DataType.Currency)] // Указывает, что это денежный тип
        [Column(TypeName = "decimal(18, 2)")]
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
        [Required]
        [Display(Name = "Производитель")]
        public int ProducerId { get; set; }
        public Producer? Producer { get; set; }
    }
}
