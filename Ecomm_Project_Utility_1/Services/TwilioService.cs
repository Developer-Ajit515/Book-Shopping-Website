using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Twilio;
using Twilio.Exceptions;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Ecomm_Project_Utility_1.Services
{
    public class TwilioService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _fromPhone;
        private readonly string _fromWhatsApp;
        private readonly ILogger<TwilioService> _logger;
        private readonly EmailSender _emailSender;
        private readonly IConfiguration _config;

        // ✅ In-memory OTP store (phone => (Otp, Expiry))
        private static readonly ConcurrentDictionary<string, (string Otp, DateTime Expiry)> _otpStore = new();

        public TwilioService(
            IOptions<TwilioSettings> options,
            ILogger<TwilioService> logger,
            IConfiguration config,
            EmailSender emailSender)
        {
            var cfg = options.Value;
            _logger = logger;
            _config = config;
            _emailSender = emailSender;

            _accountSid = cfg.AccountSID;
            _authToken = cfg.AuthToken;
            _fromPhone = cfg.FromPhoneNumber;
            _fromWhatsApp = cfg.FromWhatsApp;

            if (string.IsNullOrWhiteSpace(_accountSid) || string.IsNullOrWhiteSpace(_authToken))
                throw new Exception("❌ Missing Twilio credentials in appsettings.json.");

            TwilioClient.Init(_accountSid, _authToken);
            _logger.LogInformation("✅ Twilio client initialized successfully.");
        }

        private string Normalize(string phone) =>
            string.IsNullOrWhiteSpace(phone)
                ? null
                : (phone.StartsWith("+") ? phone.Trim() : $"+91{phone.Trim()}");

        private void CleanupExpired()
        {
            var expired = _otpStore.Where(kv => kv.Value.Expiry < DateTime.UtcNow).Select(kv => kv.Key).ToList();
            foreach (var key in expired)
                _otpStore.TryRemove(key, out _);
        }

        // ✅ Generate & send OTP via SMS and fallback Email/WhatsApp
        public async Task SendOtpAsync(string phone, string email = null)
        {
            phone = Normalize(phone);
            if (string.IsNullOrEmpty(phone))
            {
                _logger.LogWarning("⚠️ Phone number missing for OTP send.");
                return;
            }

            CleanupExpired();
            var otp = new Random().Next(100000, 999999).ToString();
            _otpStore[phone] = (otp, DateTime.UtcNow.AddMinutes(5));

            string msg = $"Your OTP is {otp}. It expires in 5 minutes.";

            try
            {
                // 🟩 Primary: SMS
                await MessageResource.CreateAsync(
                    body: msg,
                    from: new PhoneNumber(_fromPhone),
                    to: new PhoneNumber(phone)
                );
                _logger.LogInformation($"✅ OTP SMS sent successfully to {phone}");
            }
            catch (ApiException ex)
            {
                _logger.LogError(ex, $"❌ Twilio SMS OTP failed for {phone}. Trying WhatsApp fallback...");
                await TryWhatsAppAsync(phone, msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Unexpected error while sending OTP SMS to {phone}");
            }

            // 🟦 Optional Email Fallback
            if (!string.IsNullOrEmpty(email))
            {
                try
                {
                    string htmlMessage = $@"
                        <h2>OTP Verification</h2>
                        <p>Dear User,</p>
                        <p>Your OTP is <strong>{otp}</strong>.</p>
                        <p>This code will expire in <b>5 minutes</b>.</p>
                        <p>Thank you,<br/>Ecomm Team</p>";

                    await _emailSender.SendEmailAsync(email, "Your OTP Code", htmlMessage);
                    _logger.LogInformation($"📧 OTP email sent successfully to {email}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Failed to send OTP email to {email}");
                }
            }
        }

        // ✅ Verify OTP
        public Task<bool> VerifyOtpAsync(string phone, string enteredOtp)
        {
            phone = Normalize(phone);
            CleanupExpired();

            if (_otpStore.TryGetValue(phone, out var rec)
                && DateTime.UtcNow <= rec.Expiry
                && rec.Otp == enteredOtp)
            {
                _otpStore.TryRemove(phone, out _);
                _logger.LogInformation($"✅ OTP verified successfully for {phone}");
                return Task.FromResult(true);
            }

            _logger.LogWarning($"⚠️ Invalid or expired OTP for {phone}");
            _otpStore.TryRemove(phone, out _);
            return Task.FromResult(false);
        }

        // ✅ Send message via WhatsApp fallback
        private async Task TryWhatsAppAsync(string to, string msg)
        {
            try
            {
                await MessageResource.CreateAsync(
                    body: msg,
                    from: new PhoneNumber($"whatsapp:{_fromWhatsApp}"),
                    to: new PhoneNumber($"whatsapp:{to}")
                );
                _logger.LogInformation($"💬 WhatsApp fallback message sent to {to}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ WhatsApp fallback failed for {to}");
            }
        }

        // ✅ General SMS sender (reused by order notifications)
        public async Task SendSmsAsync(string phone, string msg)
        {
            phone = Normalize(phone);
            if (string.IsNullOrEmpty(phone))
            {
                _logger.LogWarning("⚠️ SMS send skipped: invalid phone number.");
                return;
            }

            try
            {
                await MessageResource.CreateAsync(
                    body: msg,
                    from: new PhoneNumber(_fromPhone),
                    to: new PhoneNumber(phone)
                );
                _logger.LogInformation($"📩 SMS sent successfully to {phone}");
            }
            catch (ApiException ex)
            {
                _logger.LogError(ex, $"❌ SMS failed for {phone}, trying WhatsApp fallback...");
                await TryWhatsAppAsync(phone, msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Unexpected error sending SMS to {phone}");
            }
        }

        // ✅ Make a Twilio voice call (text-to-speech)
        public async Task MakeVoiceCallAsync(string to, string message)
        {
            to = Normalize(to);
            if (string.IsNullOrEmpty(to))
            {
                _logger.LogWarning("⚠️ Voice call skipped: invalid phone number.");
                return;
            }

            try
            {
                var twiml = new Twiml($"<Response><Say voice='alice'>{message}</Say></Response>");
                await CallResource.CreateAsync(
                    to: new PhoneNumber(to),
                    from: new PhoneNumber(_fromPhone),
                    twiml: twiml.ToString()
                );
                _logger.LogInformation($"📞 Voice call made successfully to {to}");
            }
            catch (ApiException ex)
            {
                _logger.LogError(ex, $"❌ Voice call API error for {to}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Unexpected error while making voice call to {to}");
            }
        }

        // ✅ Combined method for Order Status notifications
        public async Task NotifyOrderStatusAsync(string phone, string message)
        {
            if (string.IsNullOrEmpty(phone))
            {
                _logger.LogWarning("⚠️ Order status notification skipped: missing phone.");
                return;
            }

            await SendSmsAsync(phone, message);
            await MakeVoiceCallAsync(phone, message);
        }
    }
}
