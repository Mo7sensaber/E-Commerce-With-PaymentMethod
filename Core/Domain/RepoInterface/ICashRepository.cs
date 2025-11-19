using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepoInterface
{
    public interface ICashRepository
    {
        Task<string?> GetAsync(string key);
        Task SetAsync(string key, string value, TimeSpan time);
    }
}
