using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_Utility_1
{
    namespace Ecomm_Project_Utility_1
    {
        public class StripeSettings
        {
            public string BaseDomain { get; set; } = string.Empty;
            public string PublishableKey { get; set; } = string.Empty;
            public string SecretKey { get; set; } = string.Empty; // ✅ Fix this missing property
        }
    }

}
