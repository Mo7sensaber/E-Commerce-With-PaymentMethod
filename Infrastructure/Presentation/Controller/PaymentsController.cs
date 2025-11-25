using Domain.RepoInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbastraction;
using Shared.BasketDtos;
using Shared.PaymentDTOS;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController(IServiceManager manager) : ControllerBase
    {
        [HttpPost("{BasketId}")]
        [Authorize]
        public async Task<ActionResult<BasketCustomerDto>> CreateOrUpdatePaymentIntent(string BasketId)
        {
            var paymentIntent = await manager.PaymentService.CreateOrUpdatePaymentIntent(BasketId);
            return Ok(paymentIntent);
        }
    }
}
