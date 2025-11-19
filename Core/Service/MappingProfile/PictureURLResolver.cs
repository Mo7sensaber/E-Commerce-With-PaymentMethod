using AutoMapper;
using Domain.Model.Products;
using Microsoft.Extensions.Configuration;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfile
{
    public class PictureURLResolver : IValueResolver<Product, ProductDTo, string>
    {
        private readonly IConfiguration configuration;

        public PictureURLResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Product source, ProductDTo destination, string destMember, ResolutionContext context)
        {
            if(string.IsNullOrEmpty(source.PictureUrl))
            {
                return string.Empty;
            }
            else
            {
                var URL= $"{configuration.GetSection("URLs")["BaseURL"]}{source.PictureUrl}";
                return URL;
            }

        }
    }
}
