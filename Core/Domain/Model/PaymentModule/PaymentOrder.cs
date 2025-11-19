using Domain.Model.OederModule;
using Domain.Model.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.PaymentModule
{
    public class PaymentOrder: BaseEntity<int>
    {
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string PaymentMethod { get; set; } = string.Empty;

        public string TransactionId { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        // optional FK to Order (يفترض عندك Order entity)
        public int? OrderId { get; set; }
         public Order? Order { get; set; } 
    }
}
