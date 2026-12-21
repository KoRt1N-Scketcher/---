using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IceCreamShop.Api.Models
{
    public class Purchase
    {
        [Key]
        public int PurchaseId { get; set; }

        [Required(ErrorMessage = "Укажите номер чека")]
        [StringLength(30)]
        public string ReceiptNumber { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(300)]
        public string Notes { get; set; }

        public ICollection<PurchaseItem> PurchaseItems { get; set; }
    }
}
