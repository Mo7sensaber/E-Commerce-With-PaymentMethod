using Domain.Model.OederModule;
using Domain.RepoInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
    class OrderSpecifiation : Specifications<Order, Guid>
    {
        public OrderSpecifiation(string Email):base(o=>o.BuyerEmail==Email)
        {
            AddInclude(o => o.DelivaryMethod);
            AddInclude(o => o.Items);
            AddOrderByDecending(o => o.OrderDate);

        }
        public OrderSpecifiation(Guid Id) : base(o => o.Id==Id)
        {
            AddInclude(o => o.DelivaryMethod);
            AddInclude(o => o.Items);
            AddOrderByDecending(o => o.OrderDate);

        }

    }
}
