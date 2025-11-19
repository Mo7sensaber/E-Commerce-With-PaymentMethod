using Shared.PaymentDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IPaymentService
    {
        // ينشئ او يحدث Payment intent مبنيًا على basketId (لو انت بتتعامل مع basket)
        Task<PaymentDto> CreateOrUpdatePaymentIntentAsync(string basketId);

        // لو انت بتعمل دفع مرتبط بالاوردَر مباشرةً:
        Task<PaymentDto> CreatePaymentForOrderAsync(int orderId, decimal amount);

        // استعلام حالة الدفع بواسطة orderId
        Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId);

        // معالجة webhook من Paymob (payload كامل): ترجع نتيجة ابسط
        Task<WebhookResultDto> HandlePaymobWebhookAsync(string payload);
    }
}
