using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<ShoppingCart> ListCart { get; set; }
        public OrderHeader OrderHeader { get; set; }

        public string PaymentMethod { get; set; }

        public IEnumerable<UserAddress>? SavedAddresses { get; set; }


    }
}
