//using AutoMapper;
//using Domain.Model.IdentityModule;
//using Domain.RepoInterface;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Configuration;
//using ServiceAbastraction;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Service
//{
//    public class ServiceManager /*: IServiceManager*/
//    {
//        private readonly IUnitOfWork unitOfWork;
//        private readonly IBascketRepository repository;
//        private readonly IMapper mapper;
//        private readonly UserManager<ApplicationUser> user;
//        private readonly IConfiguration configuration;

//        private  Lazy<IProductService> productServices => new Lazy<IProductService>(() => new ProductService(unitOfWork, mapper));

//        public IProductService ProductService => productServices.Value;
//        private Lazy<IBascketService> bascketService => new Lazy<IBascketService>(() => new BascketService(repository, mapper));
//        public IBascketService BracketService => bascketService.Value;

//        private Lazy<IAuthentecationService> authentecationServices => new Lazy<IAuthentecationService>(() => new AuthentacationService(user,configuration,mapper));

//        public IAuthentecationService authentecationService => authentecationServices.Value;

//        private Lazy<IOrederService> orederServices => new Lazy<IOrederService>(() => new OrderService(mapper,repository,unitOfWork));

//        public IOrederService orederService => orederServices.Value;

//        public ServiceManager(IUnitOfWork unitOfWork,IBascketRepository repository,IMapper mapper,UserManager<ApplicationUser> user,IConfiguration configuration)
//        {
//            this.unitOfWork = unitOfWork;
//            this.repository = repository;
//            this.mapper = mapper;
//            this.user = user;
//            this.configuration = configuration;
//        }

//    }
//}
