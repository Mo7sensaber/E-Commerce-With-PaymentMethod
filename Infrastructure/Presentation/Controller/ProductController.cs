using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Cash;
using ServiceAbastraction;
using Shared;
using Shared.Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductsController : ControllerBase
    {
        private readonly IServiceManager manager;

        public ProductsController(IServiceManager manager)
        {
            this.manager = manager;
        }
        [HttpGet]
        //[Cashe]
        public async Task<ActionResult<Pagination<ProductDTo>>> GetAllProduct([FromQuery] PutQuery query)
        {
            var products = await manager.ProductService.GetAllProductsAsync(query);
            return Ok(products);
        }
        [Authorize(Roles ="SuperAdmin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTo>> GetProductById(int id)
        {
            var product=await manager.ProductService.GetProductByIdAsync(id);
            return Ok(product);
        }
        [HttpGet("types")]
        [Cashe]
        public async Task<ActionResult<IEnumerable<TypeDTo>>> GetAllTypes()
        {
            var types=await manager.ProductService.GetAllTypesAsync();
            return Ok(types);
        }
        [HttpGet("brands")]
        [Cashe]
        public async Task<ActionResult<IEnumerable<BrandDTo>>> GetAllBrands()
        {
            var brands =await manager.ProductService.GetAllBrandsAsync();
            return Ok(brands);
        }

    }
}
