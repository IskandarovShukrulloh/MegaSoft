using MegaSoft.Models.Components;
using MegaSoft.Models.Computers;

namespace MegaSoft.Models.Accessories
{
    public class CaseBlock : ComponentBase
    {
        public ICollection<HomePc> HomePcs { get; set; } = new List<HomePc>();
        public ICollection<PcBuilder> UserPcs { get; set; } = new List<PcBuilder>();

    }
}
