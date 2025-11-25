using Domain.RepoInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbastraction
{
    public interface IServiceManager
    {
        IProductService ProductService { get; }
        IBascketService BracketService { get; }
        IAuthentecationService authentecationService { get; }
        IOrederService orederService { get; }
        IPaymentService PaymentService { get; }

    }
}
