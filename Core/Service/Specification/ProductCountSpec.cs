using Domain.Model.Products;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
     class ProductCountSpec : Specifications<Product, int>
    {
        public ProductCountSpec(PutQuery query) : base
            (p => (!query.BrandId.HasValue || p.BrandId == query.BrandId) 
            && (!query.TypeId.HasValue || p.TypeId == query.TypeId) &&
            (string.IsNullOrEmpty(query.search) || p.Name.ToLower().Contains(query.search.ToLower())))
        {
        }
    }
}
