using MegaSoft.Models.Computers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MegaSoft.Models.Components
{
    public class GPU : ComponentBase
    {
        public ICollection<HomePc> HomePcs { get; set; } = new List<HomePc>();
        public ICollection<PcBuilder> UserPcs { get; set; } = new List<PcBuilder>();

    }
}
