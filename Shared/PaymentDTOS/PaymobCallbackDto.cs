using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.PaymentDTOS
{
    public class PaymobCallbackDto
    {
        public string OrderId { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;

        public bool Success { get; set; }
        public string TransactionId { get; set; } = "";



    }
}
