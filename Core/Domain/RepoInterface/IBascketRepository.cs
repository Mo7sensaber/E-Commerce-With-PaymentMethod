using Domain.Model.BascketMedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepoInterface
{
    public interface IBascketRepository
    {
        Task<BascketCustomer?> GetBascket(string key);
        Task<BascketCustomer?> CreateOrUpdateBascket(BascketCustomer bascket,TimeSpan? time=null);
        Task<bool> DeleteBascket(string id);

    }
}
