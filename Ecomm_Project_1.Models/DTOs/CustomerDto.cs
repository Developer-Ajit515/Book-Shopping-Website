using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models.DTOs
{

    public class CustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime JoinedOn { get; set; }
        public int TotalOrders { get; set; }
    }
}
