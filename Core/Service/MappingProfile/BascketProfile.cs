using AutoMapper;
using Domain.Model.BascketMedule;
using Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class BascketProfile:Profile
    {
        public BascketProfile()
        {

            CreateMap<BascketCustomer, BasketCustomerDto>().ReverseMap();
            CreateMap<BascketItem, BasketItemDto>().ReverseMap();

        }
    }
}
