using Shared;
using Shared.Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IProductService
    {
         Task<Pagination<ProductDTo>> GetAllProductsAsync(PutQuery query);
         Task<ProductDTo?> GetProductByIdAsync(int id);
         Task<IEnumerable<BrandDTo>> GetAllBrandsAsync();
         Task<IEnumerable<TypeDTo>> GetAllTypesAsync();
    }
}
