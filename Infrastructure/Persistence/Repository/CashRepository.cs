using Domain.RepoInterface;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    public class CashRepository(IConnectionMultiplexer connection) : ICashRepository
    {
        private readonly IDatabase database = connection.GetDatabase();
        public async Task<string?> GetAsync(string key)
        {
            var value =await database.StringGetAsync(key);
            if (value.IsNullOrEmpty)
                return null;
            return value.ToString();
        }

        public async Task SetAsync(string key, string value, TimeSpan time)
        {
            await database.StringSetAsync(key, value, time);
        }
    }
}
