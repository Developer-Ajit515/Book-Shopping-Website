using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomm_Project_1.Models
{
    public class OrderHeader
    {
        [Key]
        public int Id { get; set; }

        [BindNever]
        public string? ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }

        
        [DataType(DataType.DateTime)]
        public DateTime? OrderDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ShippingDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        public string? CouponCode { get; set; }
        public string? ShippingMethod { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ShippingCharge { get; set; }

        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OrderTotal { get; set; }

        public string? SessionId { get; set; }
        public string? PaymentIntentId { get; set; }
        
        public string? StripePaymentIntentId { get; set; }

        public string? TrackingNumber { get; set; }

        [Display(Name = "Saved Address")]
        public int? SelectedAddressId { get; set; }

        public string? Carrier { get; set; }

        [BindNever]
        public string? OrderStatus { get; set; }

        [BindNever]
        public string? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }   // Example: "COD", "CreditCard", "Razorpay", "Stripe", "PayPal"


        [DataType(DataType.DateTime)]
        public DateTime? PaymentDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? PaymentDueDate { get; set; }

        public string? TransactionId { get; set; }
        public DateTime? CancelledDate { get; set; }



        [Display(Name = "Full Name")]
        public string? Name { get; set; }

        
        [Display(Name = "Street Address")]
        public string? StreetAddress { get; set; }

        
        [Display(Name = "City")]
        public string? City { get; set; }

        [Display(Name = "State")]
        public string? State { get; set; }

        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        public string? OrderNotes { get; set; }

       
        public string? PhoneNumber { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
        public string? Email { get; set; } = string.Empty;
        

    }
}