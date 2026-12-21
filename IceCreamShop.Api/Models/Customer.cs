using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace IceCreamShop.Api.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Укажите ФИО покупателя")]
        [StringLength(150)]
        public string FullName { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(30)]
        public string LoyaltyCardNumber { get; set; }

        [JsonIgnore]
        public ICollection<Purchase> Purchases { get; set; }
    }
}
