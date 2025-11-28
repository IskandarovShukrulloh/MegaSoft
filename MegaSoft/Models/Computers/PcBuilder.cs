using MegaSoft.Data;
using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Monitor = MegaSoft.Models.Components.Monitor;

namespace MegaSoft.Models.Computers
{
    public class PcBuilder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // связь с пользователем
        public AppUser? User { get; set; }

        // 💰 Общая цена сборки
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        // ================================================================
        //               СВЯЗИ С КОМПОНЕНТАМИ (FK)
        // ================================================================

        [Display(Name = "Процессор")]
        public int CPUId { get; set; }
        public CPU? CPU { get; set; }

        [Display(Name = "Материнская плата")]
        public int MotherboardId { get; set; }
        public Motherboard? Motherboard { get; set; }

        [Display(Name = "Видеокарта")]
        public int GPUId { get; set; }
        public GPU? GPU { get; set; }

        [Display(Name = "ОЗУ")]
        public int RAMId { get; set; }
        [NotMapped]
        public Storage? RAM { get; set; }

        [Display(Name = "Накопитель")]
        public int StorageId { get; set; }
        public Storage? Storage { get; set; }

        [Display(Name = "Корпус")]
        public int CaseBlockId { get; set; }
        public CaseBlock? CaseBlock { get; set; }

        [Display(Name = "Монитор")]
        public int MonitorId { get; set; }
        public Monitor? Monitor { get; set; }

        [Display(Name = "Клавиатура")]
        public int KeyboardId { get; set; }
        public Keyboard? Keyboard { get; set; }

        [Display(Name = "Мышь")]
        public int MouseId { get; set; }
        public Mouse? Mouse { get; set; }

        [Display(Name = "Коврик")]
        public int MousepadId { get; set; }
        public Mousepad? Mousepad { get; set; }
    }
}
