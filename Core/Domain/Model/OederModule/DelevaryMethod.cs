using Domain.Model.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.OederModule
{
    public class DelevaryMethod:BaseEntity<int>
    {
        [MaxLength(50)]
        public string ShortName { get; set; } = default!;
        [MaxLength(100)]
        public string Description { get; set; } = default!;
        [MaxLength(50)]
        public string DeliveryTime { get; set; } = default!;
        [Precision(8, 2)]
        public decimal Cost { get; set; }

    }
}
