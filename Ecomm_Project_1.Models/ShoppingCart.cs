using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomm_Project_1.Models
{
    public class ShoppingCart
    {
        public ShoppingCart()
        {
            Count = 1;
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ✅ Auto-increment
        [BindNever]
        public int Id { get; set; }

        // Foreign key to ApplicationUser (string, not int)
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; }

        // Foreign key to Product
        [Required]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [Range(1, 1000, ErrorMessage = "Please enter a quantity between 1 and 1000")]
        public int Count { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

    }
}
