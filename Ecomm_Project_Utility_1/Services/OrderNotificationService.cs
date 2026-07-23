using Ecomm_Project_1.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using System.Threading.Tasks;

namespace Ecomm_Project_Utility_1.Services
{
    public class OrderNotificationService
    {
        private readonly IEmailSender _emailSender;
        private readonly TwilioService _twilioService;
        private readonly ILogger<OrderNotificationService> _logger;

        public OrderNotificationService(IEmailSender emailSender, TwilioService twilioService, ILogger<OrderNotificationService> logger)
        {
            _emailSender = emailSender;
            _twilioService = twilioService;
            _logger = logger;
        }

        // 🔹 When order is placed
        public async Task NotifyOrderPlacedAsync(OrderHeader order)
        {
            string subject = $"Order #{order.Id} Placed Successfully!";
            string message = $"Thank you {order.ApplicationUser.Name}, your order #{order.Id} for ₹{order.OrderTotal} has been placed successfully.";

            await SendNotifications(order, subject, message);
        }

        public Task NotifyOrderUpdatedAsync(OrderHeader order, string status)
    => NotifyOrderStatusAsync(order, $"Your order #{order.Id} status has been updated to {order.OrderStatus}.");

        private async Task NotifyOrderStatusAsync(OrderHeader order, string v)
        {
            throw new NotImplementedException();
        }


        // 🔹 When order is confirmed
        public async Task NotifyOrderConfirmedAsync(OrderHeader order)
        {
            string subject = $"Order #{order.Id} Confirmed!";
            string message = $"Your order #{order.Id} has been confirmed and is now being prepared for shipment.";

            await SendNotifications(order, subject, message);
        }

        // 🔹 When order is shipped
        public async Task NotifyOrderShippedAsync(OrderHeader order)
        {
            string subject = $"Order #{order.Id} Shipped!";
            string message = $"Your order #{order.Id} has been shipped via {order.Carrier ?? "our courier"} (Tracking: {order.TrackingNumber ?? "N/A"}).";

            await SendNotifications(order, subject, message);
        }

        // 🔹 When order is delivered
        public async Task NotifyOrderDeliveredAsync(OrderHeader order)
        {
            string subject = $"Order #{order.Id} Delivered!";
            string message = $"Your order #{order.Id} has been successfully delivered. Thank you for shopping with us!";

            await SendNotifications(order, subject, message);
        }

        // 🔹 When order is cancelled
        public async Task NotifyOrderCancelledAsync(OrderHeader order)
        {
            string subject = $"Order #{order.Id} Cancelled!";
            string message = $"Your order #{order.Id} has been cancelled. Refund will be processed within 5–7 days if applicable.";

            await SendNotifications(order, subject, message);
        }

        // ========================
        // SHARED NOTIFICATION LOGIC
        // ========================
        private async Task SendNotifications(OrderHeader order, string subject, string message)
        {
            try
            {
                // Send Email
                if (!string.IsNullOrEmpty(order.ApplicationUser?.Email))
                    await _emailSender.SendEmailAsync(order.ApplicationUser.Email, subject, message);

                // Send SMS
                if (!string.IsNullOrEmpty(order.ApplicationUser?.PhoneNumber))
                    await _twilioService.SendSmsAsync(order.ApplicationUser.PhoneNumber, message);

                // Optional: Make a voice call (text-to-speech)
                if (!string.IsNullOrEmpty(order.ApplicationUser?.PhoneNumber))
                {
                    await _twilioService.MakeVoiceCallAsync(order.ApplicationUser.PhoneNumber,
                        $"Hello {order.ApplicationUser.Name}, this is an update for your order. {message}");
                }

                _logger.LogInformation($"✅ Notification sent for Order #{order.Id}: {subject}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to send notifications for Order #{order.Id}");
            }
        }
    }
}
