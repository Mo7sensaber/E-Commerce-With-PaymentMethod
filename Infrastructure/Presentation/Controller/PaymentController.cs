using Domain.RepoInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using ServiceAbastraction;
using Shared.PaymentDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }

        // Create or Update PaymentIntent for Basket
        [HttpPost("basket/{basketId}")]
        public async Task<ActionResult<PaymentDto>> CreateOrUpdatePaymentForBasket(string basketId)
        {
            var payment = await paymentService.CreateOrUpdatePaymentIntentAsync(basketId);
            return Ok(payment);
        }

        // Create Payment For Order
        [HttpPost("order/{orderId}")]
        public async Task<ActionResult<PaymentDto>> CreatePaymentForOrder(int orderId, [FromBody] decimal amount)
        {
            var payment = await paymentService.CreatePaymentForOrderAsync(orderId, amount);
            return Ok(payment);
        }

        // Get Payment By Order
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<PaymentDto?>> GetPaymentByOrderId(int orderId)
        {
            var payment = await paymentService.GetPaymentByOrderIdAsync(orderId);
            if (payment == null) return NotFound("Payment not found for this order");
            return Ok(payment);
        }

        // Paymob Webhook Callback
        [HttpPost("webhook")]
        public async Task<ActionResult<WebhookResultDto>> HandlePaymobWebhook()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            var result = await paymentService.HandlePaymobWebhookAsync(body);
            if (!result.Handled)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
