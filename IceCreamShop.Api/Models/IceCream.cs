using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace IceCreamShop.Api.Models
{
    public class IceCream
    {
        [Key]
        public int IceCreamId { get; set; }

        [Required(ErrorMessage = "Укажите наименование мороженого")]
        [StringLength(150)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Укажите вкус")]
        [StringLength(100)]
        public string Flavor { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        [Required]
        public int ManufacturerId { get; set; }

        [ForeignKey("ManufacturerId")]
        public Manufacturer Manufacturer { get; set; }

        [Range(10, 5000)]
        public int WeightGrams { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; }

        [JsonIgnore]
        public ICollection<PurchaseItem> PurchaseItems { get; set; }
    }
}
