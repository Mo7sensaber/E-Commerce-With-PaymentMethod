using Domain.RepoInterface;
using ServiceAbastraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service.Specification
{
    public class CashService : ICashService
    {
        private readonly ICashRepository cashRepository;

        public CashService(ICashRepository cashRepository)
        {
            this.cashRepository = cashRepository;
        }
        public async Task<string?> GetAsync(string key)
        {
            return await cashRepository.GetAsync(key);
        }

        public async Task SetAsync(string key, object value, TimeSpan time)
        {
            var valueString = JsonSerializer.Serialize(value);
            await cashRepository.SetAsync(key, valueString, time);
        }
    }
}
