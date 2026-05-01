using Pustok.Models.Base;

namespace Pustok.Models
{
    public class Brand : BaseEntity
    {
        public List<Product> Products { get; set; }
    }
}
