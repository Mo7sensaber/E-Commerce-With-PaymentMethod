using AutoMapper;
using Domain.Exceptionss;
using Domain.Model.Products;
using Domain.RepoInterface;
using Service.Specification;
using ServiceAbastraction;
using Shared;
using Shared.Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductService(IUnitOfWork unitOfWork,IMapper mapper) 
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<BrandDTo>> GetAllBrandsAsync()
        {
            var repo=await unitOfWork.Repository<ProductBrand,int>().GetAllAsync();
            return mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandDTo>>(repo); 
        }

        public async Task<Pagination<ProductDTo>> GetAllProductsAsync(PutQuery query)
        {
            var spec = new GetProductTypeAndBrandSpec(query);
            var repo=await unitOfWork.Repository<Product, int>().GetAllSpecAsync(spec);
            var Data= mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTo>>(repo); 
            var productCount = repo.Count();
            var countSpec = new ProductCountSpec(query);
            var TotalProd=await unitOfWork.Repository<Product,int>().TotalCount(countSpec);
            return new Pagination<ProductDTo>(query.PageNumber, query.PageSize, TotalProd, Data);
        }

        public async Task<IEnumerable<TypeDTo>> GetAllTypesAsync()
        {
            var repo =await unitOfWork.Repository<ProductType, int>().GetAllAsync();
            return mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDTo>>(repo);
        }

        public async Task<ProductDTo?> GetProductByIdAsync(int id)
        {
            var spec = new GetProductTypeAndBrandSpec(id);
            var repo =await unitOfWork.Repository<Product, int>().GetByIdSpecAsync(spec);
            if (repo == null)
            {
                throw new ProductNotFound(id);
            }
            return mapper.Map<Product, ProductDTo>(repo);
        }
    }
}
