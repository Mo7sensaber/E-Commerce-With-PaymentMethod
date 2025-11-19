using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbastraction;
using Shared.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController:ControllerBase
    {
        private readonly IServiceManager manager;

        public OrdersController(IServiceManager manager)
        {
            this.manager = manager;
        }
        [HttpPost("CreateOrder")]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderToCreateDto createOrder)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            if (Email == null)
            {
                return Unauthorized();
            }
            var order =await manager.orederService.CreateOrder(createOrder, Email);
            return Ok(order);
        }
        [HttpGet("deliveryMethods")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetAllMethod()
        {
            var methods= await manager.orederService.GetAllDeliveryMethods();
            return Ok(methods);
        }
        [HttpGet("GetAllOrdersForUser")]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetAllOrdersUser()
        {
            var Email =User.FindFirstValue(ClaimTypes.Email) ;
            if (Email == null)
            {
                return Unauthorized();
            }
            var orders = await manager.orederService.GetAllOrder(Email);
            return Ok(orders);
        }
        [HttpGet("GetOrderById/{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderById(Guid id)
        {
            var order =await manager.orederService.GetOrderById(id);
            return Ok(order);
        }

    }
}
