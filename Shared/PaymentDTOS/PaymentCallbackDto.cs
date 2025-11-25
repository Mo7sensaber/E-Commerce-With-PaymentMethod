using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.PaymentDTOS
{
    public class PaymentCallbackDto
    {
        public string hmac { get; set; }
        public string obj { get; set; }
    }
}
