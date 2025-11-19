using Domain.Model.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.OederModule
{
    public class OrderItem: BaseEntity<int>
    {
        public ProductItemOrder itemOrder { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
