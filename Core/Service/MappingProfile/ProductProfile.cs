using AutoMapper;
using Domain.Model.Products;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDTo>()
                .ForMember(pro => pro.ProductBrand, opt => opt.MapFrom(s => s.ProductBrand.Name))
                .ForMember(pro => pro.ProductType, opt => opt.MapFrom(s => s.ProductType.Name))
                .ForMember(dist => dist.PictureUrl, opt => opt.MapFrom(s => $"https://localhost:7161/{s.PictureUrl}"));
            CreateMap<ProductBrand,BrandDTo>();
            CreateMap<ProductType, TypeDTo>();
        }
    }
}
