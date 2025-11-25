using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.PaymentDTOS
{
    public class CreatePaymentDto
    {
        public Guid OrderId { get; set; }
        public string PaymentMethod { get; set; } = "";
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGP";
        public string Email { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Phone { get; set; } = "";



    }
}
