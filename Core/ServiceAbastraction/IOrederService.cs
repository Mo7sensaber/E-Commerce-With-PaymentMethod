using Domain.Model.OederModule;
using Shared.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IOrederService
    {
        Task<OrderToReturnDto> CreateOrder(OrderToCreateDto createOrder,string Email);
        Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethods();
        Task<IEnumerable<OrderToReturnDto>> GetAllOrder(string Email);
        Task<OrderToReturnDto> GetOrderById(Guid id);
    }
}
