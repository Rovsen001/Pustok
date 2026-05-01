namespace Pustok.Models.Base
{
    public class Product : BaseEntity
    {
        public Brand Brand { get; set; }
        public string Description{ get; set; }
        public int Price { get; set; }
        public int Sale { get; set; }
        public List<Image> Image { get; set; }
    }
}
