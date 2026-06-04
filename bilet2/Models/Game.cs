using bilet2.Models.Base;

namespace bilet2.Models
{
    public class Game : BaseEntity
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public string Image { get; set; }
    }
}
