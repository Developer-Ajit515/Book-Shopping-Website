using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_Utility_1
{
    public class TwilioSettings
    {
        public string AccountSID { get; set; } = string.Empty;
        public string AuthToken { get; set; } = string.Empty;
        public string FromPhoneNumber { get; set; } = string.Empty;
        public string FromWhatsApp { get; set; } = string.Empty;
        public string VerifyServiceSid { get; set; } = string.Empty;
    }

}
