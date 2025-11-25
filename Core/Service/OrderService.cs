using AutoMapper;
using Domain.Exceptionss;
using Domain.Model.IdentityModule;
using Domain.Model.OederModule;
using Domain.Model.Products;
using Domain.RepoInterface;
using Service.Specification;
using ServiceAbastraction;
using Shared.OrderDtos;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService : IOrederService
    {
        private readonly IMapper mapper;
        private readonly IBascketRepository bascket;
        private readonly IUnitOfWork unit;

        public OrderService(IMapper mapper, IBascketRepository bascket, IUnitOfWork unit)
        {
            this.mapper = mapper;
            this.bascket = bascket;
            this.unit = unit;
        }
        public async Task<OrderToReturnDto> CreateOrder(OrderToCreateDto createOrder, string Email)
        {
            var orderAddress = mapper.Map<AddressDto, OrderAddresses>(createOrder.shipToAddress);
            var baskets = await bascket.GetBascket(createOrder.BasketId);
            if (baskets == null)
            {
                throw new BascketNotFound(createOrder.BasketId);
            }
             ArgumentNullException.ThrowIfNull(baskets.PaymentIntentId);
            var existingOrderSpec = new OrderPaymentIdSpec(baskets.PaymentIntentId);
            var orderRepo = unit.Repository<Order, Guid>();
            var existingOrder = await orderRepo.GetByIdSpecAsync(existingOrderSpec);
            if (existingOrder != null)
            {
                orderRepo.Delete(existingOrder);
                await unit.SaveChangesAsync();
            }
            var orderItems = new List<OrderItem>();
            var products = unit.Repository<Product, int>();
            foreach (var item in baskets.Items)
            {
                var product = await products.GetByIdAsync(item.Id);
                if (product == null)
                {
                    throw new ProductNotFound(item.Id);
                }
                orderItems.Add(new OrderItem
                {
                    Price = product.Price,
                    Quantity = item.Quantity,
                    itemOrder = new ProductItemOrder
                    {
                        PictureUrl = product.PictureUrl,
                        ProductId = product.Id,
                        ProductName = product.Name
                    }
                });
            }
            var delivaryMethod=await unit.Repository<DelevaryMethod,int>().GetByIdAsync(createOrder.DeliveryMethodId);
            if (delivaryMethod == null)
            {
                throw new DelevaryMethodNotFound(createOrder.DeliveryMethodId);
            }
            var subtotal = orderItems.Sum(i => i.Price * i.Quantity);
            var order = new Order(Email, orderAddress, delivaryMethod, orderItems, subtotal,baskets.PaymentIntentId);
            await orderRepo.AddAsync(order);
            await unit.SaveChangesAsync();
            return mapper.Map<Order, OrderToReturnDto>(order);
        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethods()
        {
            var delivaryMethods =await unit.Repository<DelevaryMethod, int>().GetAllAsync();
            return mapper.Map<IEnumerable<DelevaryMethod>, IEnumerable<DeliveryMethodDto>>(delivaryMethods);
        }

        public async Task<IEnumerable<OrderToReturnDto>> GetAllOrder(string Email)
        {
            var spec= new OrderSpecifiation(Email);
            var AllOrders= await unit.Repository<Order,Guid>().GetAllSpecAsync(spec);
            return mapper.Map<IEnumerable<Order>,IEnumerable<OrderToReturnDto>>(AllOrders);
        }

        public async Task<OrderToReturnDto> GetOrderById(Guid id)
        {
            var spec = new OrderSpecifiation(id);
            var order=await unit.Repository<Order, Guid>().GetByIdSpecAsync(spec);
            if (order == null)
            {
                throw new OrderNotFound(id);
            }
            return mapper.Map<Order, OrderToReturnDto>(order);

        }
    }
}
