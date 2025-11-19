using Domain.Model.BascketMedule;
using Domain.RepoInterface;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    public class BascketRepository : IBascketRepository
    {
        private readonly IConnectionMultiplexer connection;
        private readonly IDatabase database;

        public BascketRepository(IConnectionMultiplexer connection) 
        {
            this.connection = connection;
            database = connection.GetDatabase();
        }
        public async Task<BascketCustomer?> CreateOrUpdateBascket(BascketCustomer bascket, TimeSpan? time=null)
        { 
            var create= JsonSerializer.Serialize(bascket);
            var basket= await database.StringSetAsync(bascket.Id, create, time?? TimeSpan.FromDays(30));
            return basket ? bascket : null;
        }

        public async Task<bool> DeleteBascket(string id)
        {
            return await database.KeyDeleteAsync(id);
        }

        public async Task<BascketCustomer?> GetBascket(string key)
        {
            var get=await database.StringGetAsync(key);
            if (get.IsNullOrEmpty)
            {
                return null;
            }
            else
            {
                return JsonSerializer.Deserialize<BascketCustomer>(get!);
            }
        }
    }
}
