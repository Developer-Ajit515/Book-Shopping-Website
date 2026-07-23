using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class OrderConfirmationVM
    {
        public OrderHeader OrderHeader { get; set; }
        public List<Ecomm_Project_1.Models.OrderDetail> OrderDetails { get; set; } = new List<Ecomm_Project_1.Models.OrderDetail>();
    }


}
