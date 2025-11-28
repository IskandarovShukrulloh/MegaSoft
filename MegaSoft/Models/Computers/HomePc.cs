using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Monitor = MegaSoft.Models.Components.Monitor;

namespace MegaSoft.Models.Computers
{
    public class HomePc
    {
        // 🔑 Первичный ключ
        [Key]
        public int PcId { get; set; }

        // 💰 Цена сборки
        [Range(1, 150000)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        // 🖼 Изображение (опционально)
        [Display(Name = "Изображение сборки")]
        [StringLength(255)]
        public string? ImagePath { get; set; }

        // 📦 Характеристики накопителя
        [Required(ErrorMessage = "Поле 'Память ПК' обязательно.")]
        [StringLength(255, MinimumLength = 5)]
        [Display(Name = "Память ПК")]
        public string PcStorage { get; set; } = string.Empty;

        // ================================================================
        //                    RELATIONS (СВЯЗИ)
        // ================================================================

        // Клавиатура
        [Required]
        [Display(Name = "Клавиатура")]
        public int KeyboardId { get; set; }
        public Keyboard? Keyboard { get; set; }

        // Мышь
        [Required]
        [Display(Name = "Мышь")]
        public int MouseId { get; set; }
        public Mouse? Mouse { get; set; }

        // Коврик
        [Required]
        [Display(Name = "Коврик")]
        public int MousepadId { get; set; }
        public Mousepad? Mousepad { get; set; }

        // Монитор
        [Required]
        [Display(Name = "Монитор")]
        public int MonitorId { get; set; }
        public Monitor? Monitor { get; set; }

        // Процессор
        [Required]
        [Display(Name = "Процессор")]
        public int CPUID { get; set; }
        public CPU? CPU { get; set; }

        // Видеокарта
        [Required]
        [Display(Name = "Видеокарта")]
        public int GPUID { get; set; }
        public GPU? GPU { get; set; }

        // Кейс
        [Required]
        [Display(Name = "Корпус")]
        public int CaseBlockId { get; set; }
        public CaseBlock? CaseBlock { get; set; }

        // Материнская плата
        [Required]
        [Display(Name = "Материнская плата")]
        public int MotherboardId { get; set; }
        public Motherboard? Motherboard { get; set; }
    }
}
