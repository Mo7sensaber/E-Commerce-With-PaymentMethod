using AutoMapper;
using Domain.Model.OederModule;
using Shared.OrderDtos;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
        {
            //CreateMap<Source, Destination>();
            CreateMap<OrderAddresses, AddressDto>().ReverseMap();

            CreateMap<Order, OrderToReturnDto>()
                // تعيين خاصية طريقة التوصيل
                .ForMember(o => o.DeliveryMethod, f => f.MapFrom(d => d.DelivaryMethod.ShortName))
                // تعيين قائمة الأصناف: ربط خاصية OrderItems في الـ Domain بـ ItemsOrderDto في الـ DTO
                .ForMember(d => d.Items, opt => opt.MapFrom(s => s.Items))
                // تعيين الإجمالي الكلي (Total): نحتاج لتعيينها لأنها محسوبة كـ Method في الـ Order وليست خاصية عادية
                .ForMember(d => d.Total, opt => opt.MapFrom(s => s.Total()));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(i => i.ProductName, f => f.MapFrom(d => d.itemOrder.ProductName))
                .ForMember(i => i.PicUrl, f => f.MapFrom<OrderPictureUrlResolver>());

            CreateMap<DelevaryMethod, DeliveryMethodDto>().ReverseMap();
            


        }
    }
}
