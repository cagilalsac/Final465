using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Products.APP.Domain
{
    public class Product : Record
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        public double UnitPrice { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public bool IsDiscontinued { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public List<ProductStore> ProductStores { get; set; } = new List<ProductStore>();

        [NotMapped]
        public List<int> StoreIds 
        {
            get => ProductStores?.Select(ps => ps.StoreId).ToList();
            set => ProductStores = value?.Select(v => new ProductStore() { StoreId = v }).ToList();
        }
    }
}
