using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BasketDtos
{
    public class BasketItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = default!;
        [Range(1,50)]
        public int Quantity { get; set; }
        public string pictureUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public string? Brand { get; set; } = default!;
        public string? Type { get; set; } = default!;
    }
}
