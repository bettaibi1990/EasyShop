using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EasyShop_Identity.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}