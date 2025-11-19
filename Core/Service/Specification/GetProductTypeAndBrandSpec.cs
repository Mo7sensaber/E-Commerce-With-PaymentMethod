using Domain.Model.Products;
using Shared;
using Shared.Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
     class GetProductTypeAndBrandSpec : Specifications<Product, int>
    {
        public GetProductTypeAndBrandSpec(PutQuery query):base
            (p=>(!query.BrandId.HasValue || p.BrandId==query.BrandId)&&(!query.TypeId.HasValue || p.TypeId == query.TypeId)&&(string.IsNullOrEmpty(query.search)||p.Name.ToLower().Contains(query.search.ToLower())))
        {
            AddInclude(p=>p.ProductBrand);
            AddInclude(p => p.ProductType);
            switch (query.Sort)
            {
                case ProductSorting.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSorting.NameDesc:
                        AddOrderByDecending(p => p.Name);
                    break;
                case ProductSorting.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSorting.PriceDesc:
                    AddOrderByDecending(p => p.Price);
                    break;
                    default:
                    break;
            }
            ApplyPagging(query.PageNumber,query.PageSize);
        }
        public GetProductTypeAndBrandSpec(int id): base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }

    }
}
