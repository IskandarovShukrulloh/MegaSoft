using MegaSoft.Models.Computers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MegaSoft.Models.Accessories
{
    public class Mousepad : ComponentBase
    {
        public ICollection<HomePc> HomePcs { get; set; } = new List<HomePc>();
        public ICollection<PcBuilder> UserPcs { get; set; } = new List<PcBuilder>();

    }
}
