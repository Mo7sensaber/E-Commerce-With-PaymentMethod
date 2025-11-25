using Domain.Model.OederModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
     class OrderPaymentIdSpec : Specifications<Order, Guid>
    {
        public OrderPaymentIdSpec(string PaymentIntentid) : base(o=>o.PaymentIntentId==PaymentIntentid)
        {
        }
    }
}
