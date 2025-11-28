using MegaSoft.Models.Computers;
using System.ComponentModel.DataAnnotations;

namespace MegaSoft.Models.Components
{
    public class Motherboard : ComponentBase
    { 
        public ICollection<HomePc> HomePcs { get; set; } = new List<HomePc>();
        public ICollection<PcBuilder> UserPcs { get; set; } = new List<PcBuilder>();

    }
}
