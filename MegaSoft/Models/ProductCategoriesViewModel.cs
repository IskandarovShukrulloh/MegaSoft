using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using MegaSoft.Models.Computers;

namespace MegaSoft.Models.ViewModels
{
    public class ProductCategoriesViewModel
    {
        public IEnumerable<CPU>? CPUs { get; set; }
        public IEnumerable<GPU>? GPUs { get; set; }
        public IEnumerable<Mouse>? Mice { get; set; }
        public IEnumerable<Laptop>? Laptops { get; set; }
        public IEnumerable<HomePc>? HomePcs { get; set; }
        public IEnumerable<Keyboard>? Keyboards { get; set; }

    }
}
