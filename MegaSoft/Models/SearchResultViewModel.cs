using MegaSoft.Models.Computers;
using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using Monitor = MegaSoft.Models.Components.Monitor;

namespace MegaSoft.Models
{
    public class SearchResultViewModel
    {
        public string? Query { get; set; }
        public List<GPU>? GPUs { get; set; } = new();
        public List<CPU>? CPUs { get; set; } = new();
        public List<Mouse>? Mice { get; set; } = new();
        public List<Others>? Other { get; set; } = new();
        public List<Laptop>? Laptops { get; set; } = new();
        public List<Monitor>? Monitors { get; set; } = new();
        public List<Storage>? Storages { get; set; } = new();
        public List<Mousepad>? Mousepads { get; set; } = new();
        public List<Keyboard>? Keyboards { get; set; } = new();
        public List<CaseBlock>? CaseBlocks { get; set; } = new();
        public List<Motherboard>? Motherboards { get; set; } = new();

    }
}
