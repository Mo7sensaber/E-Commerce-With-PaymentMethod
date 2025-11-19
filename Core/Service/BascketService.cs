using AutoMapper;
using Domain.Exceptionss;
using Domain.Model.BascketMedule;
using Domain.RepoInterface;
using ServiceAbastraction;
using Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class BascketService : IBascketService
    {
        private readonly IBascketRepository repository;
        private readonly IMapper mapper;

        public BascketService(IBascketRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<BasketCustomerDto?> CreateOrUpdateBascketAsync(BasketCustomerDto bascket)
        {
            var baskets= mapper.Map<BasketCustomerDto, BascketCustomer>(bascket);

            var createbascket=await repository.CreateOrUpdateBascket(baskets);
            if (createbascket != null)
            {
                return await GetBascketAsync(createbascket.Id);
            }
            else
            {
                throw new Exception("Can Not Create Or Update Bascket Now");
            }
        }

        public async Task<bool> DeleteBascketAsync(string id)
        {
            var bascket =await repository.DeleteBascket(id);
            return bascket;
        }

        public async Task<BasketCustomerDto> GetBascketAsync(string key)
        {
            var bascket= await repository.GetBascket(key);
            if (bascket != null)
            {
                return mapper.Map<BascketCustomer, BasketCustomerDto>(bascket);
            }
            throw new BascketNotFound(key);

        }
    }
}
