using AutoMapper;
using Domain.Exceptionss;
using Domain.Model.OederModule;
using Domain.RepoInterface;
using Microsoft.Extensions.Configuration;
using ServiceAbastraction;
using Shared.BasketDtos;
using Shared.PaymentDTOS;
using Stripe;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class PaymentService(IConfiguration configuration,IBascketRepository bascket,IUnitOfWork unit,IMapper mapper) : IPaymentService
    {
        public async Task<BasketCustomerDto> CreateOrUpdatePaymentIntent(string basketId)
        {
            //Configure Stripe:Install-Package Stripe.net
            StripeConfiguration.ApiKey =configuration["StripeSettings:SecretKey"];
            //get basket from repository By id
            var Basket =await  bascket.GetBascket(basketId)??throw new BascketNotFound(basketId);
            //Get price from product and delivery method
            var Product = unit.Repository<Domain.Model.Products.Product, int>();
            foreach (var item in Basket.Items)
            {
                var productItem = await Product.GetByIdAsync(item.Id)?? throw new ProductNotFound(item.Id);
                item.Price = productItem.Price;
            }
            ArgumentNullException.ThrowIfNull(Basket.deliveryMethodId);
            var deliveryMethod = await unit.Repository<DelevaryMethod, int>().GetByIdAsync(Basket.deliveryMethodId.Value)
                ??throw new DelevaryMethodNotFound(Basket.deliveryMethodId.Value);
            Basket.shippingPrice = deliveryMethod.Cost;
            var BasketAmount =(long)(Basket.Items.Sum(i => i.Quantity * i.Price) + deliveryMethod.Cost) * 100;
            //Create payment intent service
            var Paymentservice= new PaymentIntentService();
            if(Basket.PaymentIntentId == null) //Create
            {
                var option = new PaymentIntentCreateOptions
                {
                    Amount = BasketAmount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };
                var paymentintent= await Paymentservice.CreateAsync(option);
                Basket.PaymentIntentId = paymentintent.Id;
                Basket.clientSecret = paymentintent.ClientSecret;
            }
            else //Update
            {
                var option = new PaymentIntentUpdateOptions
                {
                    Amount = BasketAmount,
                };
                await Paymentservice.UpdateAsync(Basket.PaymentIntentId, option);
            }
            await bascket.CreateOrUpdateBascket(Basket);
            return mapper.Map<BasketCustomerDto>(Basket);
        }
    }
}
