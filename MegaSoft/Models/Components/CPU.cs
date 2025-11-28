using MegaSoft.Models.Computers;

namespace MegaSoft.Models.Components
{
    public class CPU : ComponentBase
    {
        public ICollection<HomePc> HomePcs { get; set; } = new List<HomePc>();
        public ICollection<PcBuilder> UserPcs { get; set; } = new List<PcBuilder>();

    }
}
