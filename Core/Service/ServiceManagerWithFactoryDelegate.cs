using Domain.RepoInterface;
using ServiceAbastraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ServiceManagerWithFactoryDelegate(Func<IProductService> ProductFac,Func<IBascketService> BasketFac,
        Func<IAuthentecationService> AuthentecationFac,Func<IOrederService> OrderFac, Func<IPaymentService> PayFunc) : IServiceManager
    {
        public IProductService ProductService => ProductFac.Invoke();

        public IBascketService BracketService => BasketFac.Invoke();

        public IAuthentecationService authentecationService => AuthentecationFac.Invoke();

        public IOrederService orederService => OrderFac.Invoke();

        public IPaymentService PaymentService => PayFunc.Invoke();
    }
}
