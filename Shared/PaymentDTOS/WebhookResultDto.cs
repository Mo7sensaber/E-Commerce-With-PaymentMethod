using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.PaymentDTOS
{
    public class WebhookResultDto
    {
        public bool Handled { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
