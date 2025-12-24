using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using MegaSoft.Models.Computers;
using System.ComponentModel.DataAnnotations;

namespace MegaSoft.Models
{
    public class Producer
    {
        [Key]
        public int ProducerId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public required string ProducerName { get; set; }

        public ICollection<CPU> CPUs { get; set; } = new List<CPU>();
        public ICollection<GPU> GPUs { get; set; } = new List<GPU>();
        public ICollection<Laptop> Laptops { get; set; } = new List<Laptop>();
        public ICollection<Storage> Storages { get; set; } = new List<Storage>();
        public ICollection<Motherboard> Motherboards { get; set; } = new List<Motherboard>();
        public ICollection<Components.Monitor> Monitors { get; set; } = new List<Components.Monitor>();


        //                  Components ---> Accessories
        public ICollection<Mouse> Mice { get; set; } = new List<Mouse>();
        public ICollection<Others> Others { get; set; } = new List<Others>();
        public ICollection<Mousepad> Mousepads { get; set; } = new List<Mousepad>();
        public ICollection<Keyboard> Keyboards { get; set; } = new List<Keyboard>();
        public ICollection<CaseBlock> CaseBlocks { get; set; } = new List<CaseBlock>();


    }
}
