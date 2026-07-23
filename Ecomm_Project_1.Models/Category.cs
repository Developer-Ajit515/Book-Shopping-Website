using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public int? DisplayOrder { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
