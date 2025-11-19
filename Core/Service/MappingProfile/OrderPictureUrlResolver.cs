using AutoMapper;
using Domain.Model.OederModule;
using Microsoft.Extensions.Configuration;
using Shared.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class OrderPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly IConfiguration configuration;
        public OrderPictureUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.itemOrder.PictureUrl))
            {
                return string.Empty;
            }
            else
            {
                var URL = $"{configuration.GetSection("URLs")["BaseURL"]}{source.itemOrder.PictureUrl}";
                return URL;
            }
        }
    }
}
