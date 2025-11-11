using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EasyShop_Identity.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }
}
