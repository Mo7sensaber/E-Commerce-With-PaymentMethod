using Domain.Model.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.OederModule
{
    public class Order:BaseEntity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string userEmail, OrderAddresses address, DelevaryMethod delevaryMethod, ICollection<OrderItem> orderItems, decimal subtotal, string paymentIntentId)
        {
            BuyerEmail = userEmail;
            shipToAddress = address;
            DelivaryMethod = delevaryMethod;
            Items = orderItems;
            Subtotal = subtotal;
            PaymentIntentId = paymentIntentId;
        }

        public string BuyerEmail { get; set; } = default!;
        public OrderAddresses shipToAddress { get; set; } = default!;
        public DelevaryMethod DelivaryMethod { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = []; 
        public decimal Subtotal { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; }
        public int DelivaryMethodId { get; set; }
        public decimal Total() => Subtotal + DelivaryMethod.Cost;
        public string PaymentIntentId { get; set; } 
    }
}
