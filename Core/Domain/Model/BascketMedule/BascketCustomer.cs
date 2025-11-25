using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.BascketMedule
{
    public class BascketCustomer
    {
        public string Id { get; set; }
        public ICollection<BascketItem> Items { get; set; }
        public string? clientSecret { get; set; }
        public string? PaymentIntentId { get; set; }
        public int? deliveryMethodId { get; set; }
        public decimal? shippingPrice { get; set; }
    }
}
