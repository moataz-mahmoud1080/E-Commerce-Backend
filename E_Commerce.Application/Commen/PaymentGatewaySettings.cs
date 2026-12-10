using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Commen
{
    public class PaymentGatewaySettings
    {
        public string SecretKey { get; set; } = default!;
        public string DefulteCurrency { get; set; } = default!;
        public string WebhookSecret { get; set; }
    }
}
