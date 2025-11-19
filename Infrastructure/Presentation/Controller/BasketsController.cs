using Domain.Exceptionss;
using Microsoft.AspNetCore.Mvc;
using ServiceAbastraction;
using Shared.BasketDtos;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IServiceManager manager;

        public BasketsController(IServiceManager manager)
        {
            this.manager = manager;
        }

        // GET /api/baskets?id=...
        [HttpGet]
        public async Task<ActionResult<BasketCustomerDto>> Get([FromQuery] string id)
        {
            var basket = await manager.BracketService.GetBascketAsync(id);
            if (basket == null)
                throw new BascketNotFound(id);

            return Ok(basket);
        }

        // POST /api/baskets
        [HttpPost]
        public async Task<ActionResult<BasketCustomerDto>> CreateOrUpdate([FromBody] BasketCustomerDto basketCustomer)
        {
            var basket = await manager.BracketService.CreateOrUpdateBascketAsync(basketCustomer);
            return Ok(basket);
        }

        // DELETE /api/baskets?id=...
        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] string id)
        {
            var basket = await manager.BracketService.DeleteBascketAsync(id);
            return Ok(basket);
        }
    }
}
