using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Products.APP.Domain
{
    public class Category : Record
    {
        [Required]
        [StringLength(75)]
        public string Name { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
