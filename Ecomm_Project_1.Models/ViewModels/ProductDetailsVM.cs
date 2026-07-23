using System;
using Ecomm_Project_1.Models;  // Import your Product model namespace
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class ProductDetailsVM
    {
        
        
            public ShoppingCart ShoppingCart { get; set; }
            public Product Product { get; set; }
            public int Count { get; set; } = 1;

    }
}
