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
    }
}
