using Ecomm_Project_1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomm_Project_1.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Author { get; set; }

        public string ISBN { get; set; }

        // ✅ Use decimal for all money-related fields
        [Required]
        [Range(1, 1000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ListPrice { get; set; }

        [Required]
        [Range(1, 1000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 1000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price50 { get; set; }

        [Required]
        [Range(1, 1000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price100 { get; set; }
        [Column(TypeName = "decimal(3,2)")]
        public decimal? AverageRating { get; set; }  

        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public  virtual Category Category { get; set; }

        [Required]
        [Display(Name = "Cover Type")]
        public int CoverTypeId { get; set; }

        public virtual CoverType CoverType { get; set; }
        public int? DisplayOrder { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeliveryDate { get; set; }


        public int? SoldCount { get; set; } = 0; // default 0
        [Range(0, 10000)]
        public int? Stock { get; set; } = 0;
        public bool? IsDiscontinued { get; set; } = false;

    }
}
