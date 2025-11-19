using AutoMapper;
using Domain.Model.IdentityModule;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class IdentityProfile:Profile
    {
        public IdentityProfile()
        {
            CreateMap<AddressDto,Address>().ReverseMap();
        }
    }
}
