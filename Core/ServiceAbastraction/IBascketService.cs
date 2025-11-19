using Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IBascketService
    {
        Task<BasketCustomerDto> GetBascketAsync(string key);
        Task<BasketCustomerDto?> CreateOrUpdateBascketAsync(BasketCustomerDto bascket);
        Task<bool> DeleteBascketAsync(string id);
    }
}
