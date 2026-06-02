using Simulation_3.Models.Base;

namespace Simulation_3.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; }
        public List<Member> Members { get; set; }
    }
}
