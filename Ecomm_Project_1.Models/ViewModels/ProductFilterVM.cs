using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    namespace Ecomm_Project_1.Models.ViewModels
    {
        public class ProductFilterVM
        {
            public string? Category { get; set; }

            public decimal? MaxPrice { get; set; }

            public int? MinRating { get; set; }
        }
    }

