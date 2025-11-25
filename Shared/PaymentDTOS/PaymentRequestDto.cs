using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.PaymentDTOS
{
    public class PaymentRequestDto
    {
        public Guid OrderId { get; set; }
        public string PaymentMethod { get; set; } // "card" – "wallet"
        public decimal Amount { get; set; }
    }
}
