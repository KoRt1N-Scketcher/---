using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace IceCreamShop.Api.Models
{
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Укажите название производителя")]
        [StringLength(150)]
        public string Name { get; set; }

        [StringLength(80)]
        public string Country { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [JsonIgnore]
        public ICollection<IceCream> IceCreams { get; set; }
    }
}
