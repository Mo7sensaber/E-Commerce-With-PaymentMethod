using Domain.Model.BascketMedule;
using Shared.BasketDtos;
using Shared.PaymentDTOS;
using System;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IPaymentService
    {

        Task<BasketCustomerDto> CreateOrUpdatePaymentIntent(string basketId);
    }
}
