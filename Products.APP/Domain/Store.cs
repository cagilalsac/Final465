using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Products.APP.Domain
{
    public class Store : Record
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public List<ProductStore> ProductStores { get; set; } = new List<ProductStore>();
    }
}
