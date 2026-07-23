using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_Utility_1
{
    public static class SD
    {
        public const string Ss_CartSessionCount = "SessionCartCount";
        public const string Role_Admin = "Admin User";
        public const string Role_Employee = "Employee User";
        public const string Role_Company = "Company User";
        public const string Role_Individual = "Individual User";

        // Order Statuses
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusProcessing = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusDelivered = "Delivered";
        public const string OrderStatusDiscontinued = "Discontinued";
        public const string OrderStatusRefunded = "Refunded";

        // Payment Statuses
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayed = "DelayedPayment";
        public const string PaymentStatusRejected = "Rejected";
        public const string PaymentStatusRefunded = "Refunded";
        public const string PaymentStatusRefundPending = "RefundPending";
        public const string PaymentMethodCOD= "PaymentMethodCOD";


        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double
price100)
        {
            if (quantity < 50)
                return price;
            else if (quantity < 100)
                return price50;
            else
                return price100;
        }
        // <p>hello</p> 
        public static string ConvertToRawHtml(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;
            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i]; // <p> 
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let; // hello 
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);

        }
    }
}
