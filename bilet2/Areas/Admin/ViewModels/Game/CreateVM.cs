namespace bilet2.Areas.Admin.ViewModels.Game
{
    public class CreateVM
    {


        public string Name { get; set; }
        public string Category { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public IFormFile Photo { get; set; }


    }
}
