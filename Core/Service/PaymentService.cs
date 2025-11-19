//using AutoMapper;
//using Domain.Model.BascketMedule;
//using Domain.Model.OederModule;
//using Domain.Model.PaymentModule;
//using Domain.RepoInterface;
//using Microsoft.Extensions.Configuration;
//using ServiceAbastraction;
//using Shared.PaymentDTOS;
//using System;
//using System.Linq;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace Service
//{
//    public class PaymentService : IPaymentService
//    {
//        private readonly IUnitOfWork unitOfWork;
//        private readonly IBascketRepository basketRepository;
//        private readonly IMapper mapper;
//        private readonly IHttpClientFactory httpClientFactory;
//        private readonly IConfiguration configuration;

//        public PaymentService(
//            IUnitOfWork unitOfWork,
//            IBascketRepository basketRepository,
//            IMapper mapper,
//            IHttpClientFactory httpClientFactory,
//            IConfiguration configuration)
//        {
//            this.unitOfWork = unitOfWork;
//            this.basketRepository = basketRepository;
//            this.mapper = mapper;
//            this.httpClientFactory = httpClientFactory;
//            this.configuration = configuration;
//        }

//        /// <summary>
//        /// Creates or updates a payment intent for a basket.
//        /// Note: This implementation creates a PaymentOrder record and returns mapped DTO.
//        /// Actual integration with Paymob (HTTP calls) must be implemented where indicated.
//        /// </summary>
//        public async Task<PaymentDto> CreateOrUpdatePaymentIntentAsync(string basketId)
//        {
//            // 1. get basket (from your basket repo - not via unitOfWork generic repo)
//            var basket = await basketRepository.GetBascket(basketId);
//            if (basket == null) throw new Exception("Basket not found");

//            // 2. calculate amount (example: sum price * qty)
//            var amount = basket.Items.Sum(i => i.Price * i.Quantity);

//            // 3. create payment record (PaymentOrder entity)
//            var payment = new PaymentOrder
//            {
//                Amount = amount,
//                PaymentMethod = "Paymob",
//                Status = "Pending",
//                PaymentDate = DateTime.UtcNow
//                // OrderId left null because this is basket-level in this example
//            };

//            await unitOfWork.Repository<PaymentOrder, int>().AddAsync(payment);
//            await unitOfWork.SaveChangesAsync();

//            // 4. TODO: call Paymob (create payment session / get transaction id / redirect url etc.)
//            // Use httpClientFactory + configuration["Paymob:..."] to call Paymob APIs.
//            // For now place a dummy transaction id:
//            payment.TransactionId = Guid.NewGuid().ToString();

//            // persist the transaction id update
//            unitOfWork.Repository<PaymentOrder, int>().Update(payment);
//            await unitOfWork.SaveChangesAsync();

//            return mapper.Map<PaymentDto>(payment);
//        }

//        /// <summary>
//        /// Create a payment row for an existing order (server-side).
//        /// </summary>
//        public async Task<PaymentDto> CreatePaymentForOrderAsync(int orderId, decimal amount)
//        {
//            // verify order exists
//            var order = await unitOfWork.Repository<Order, int>().GetByIdAsync(orderId);
//            if (order == null) throw new Exception("Order not found");

//            var payment = new PaymentOrder
//            {
//                Amount = amount,
//                PaymentMethod = "Paymob",
//                Status = "Pending",
//                OrderId = orderId,
//                PaymentDate = DateTime.UtcNow
//            };

//            await unitOfWork.Repository<PaymentOrder, int>().AddAsync(payment);
//            await unitOfWork.SaveChangesAsync();

//            // TODO: call Paymob -> get real transaction id
//            payment.TransactionId = Guid.NewGuid().ToString();

//            unitOfWork.Repository<PaymentOrder, int>().Update(payment);
//            await unitOfWork.SaveChangesAsync();

//            return mapper.Map<PaymentDto>(payment);
//        }

//        /// <summary>
//        /// Get payment by order id. If repository had FindAsync we would use it; fallback to GetAllAsync + filter.
//        /// </summary>
//        public async Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId)
//        {
//            var allPayments = await unitOfWork.Repository<PaymentOrder, int>().GetAllAsync();
//            var payment = allPayments.FirstOrDefault(p => p.OrderId.HasValue && p.OrderId.Value == orderId);
//            if (payment == null) return null;
//            return mapper.Map<PaymentDto>(payment);
//        }

//        /// <summary>
//        /// Handle Paymob webhook payload (simple example).
//        /// Expects payload to contain "transaction_id" and "status" properties — adapt to real Paymob webhook shape.
//        /// </summary>
//        public async Task<WebhookResultDto> HandlePaymobWebhookAsync(string payload)
//        {
//            try
//            {
//                using var doc = JsonDocument.Parse(payload);

//                // adjust property names to actual Paymob webhook JSON
//                if (!doc.RootElement.TryGetProperty("transaction_id", out var txElement))
//                    return new WebhookResultDto { Handled = false, Message = "transaction_id not found" };

//                var txId = txElement.GetString();

//                if (string.IsNullOrEmpty(txId))
//                    return new WebhookResultDto { Handled = false, Message = "transaction_id empty" };

//                var allPayments = await unitOfWork.Repository<PaymentOrder, int>().GetAllAsync();
//                var payment = allPayments.FirstOrDefault(p => p.TransactionId == txId);

//                if (payment == null)
//                    return new WebhookResultDto { Handled = false, Message = "Payment not found" };

//                var status = "unknown";
//                if (doc.RootElement.TryGetProperty("status", out var statusElement))
//                    status = statusElement.GetString() ?? "unknown";

//                payment.Status = status;
//                unitOfWork.Repository<PaymentOrder, int>().Update(payment);
//                await unitOfWork.SaveChangesAsync();

//                // if payment linked to an order, optionally update order status
//                if (payment.OrderId.HasValue && string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase))
//                {
//                    var order = await unitOfWork.Repository<Order, int>().GetByIdAsync(payment.OrderId.Value);
//                    if (order != null)
//                    {
//                        // assume you have a method to mark as paid — if not, set a property accordingly
//                        // order.MarkAsPaid();
//                        // Example fallback: set a Paid flag or similar if exists
//                        // unitOfWork.Repository<Order, int>().Update(order);
//                        // await unitOfWork.SaveChangesAsync();
//                    }
//                }

//                return new WebhookResultDto { Handled = true, Message = "OK" };
//            }
//            catch (Exception ex)
//            {
//                return new WebhookResultDto { Handled = false, Message = ex.Message };
//            }
//        }
//    }
//}
