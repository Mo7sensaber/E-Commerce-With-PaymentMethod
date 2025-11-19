using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductDTo
    {
        public int Id { get; set; }
        public string Name { get; set; }=default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public string ProductBrand { get; set; } = default!;
        public string ProductType { get; set; } = default!;

    }
}
