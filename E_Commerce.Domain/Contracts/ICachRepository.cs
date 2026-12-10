using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface ICachRepository
    {
        Task SetAsync(string key, string value, TimeSpan? TimeToLive=null, CancellationToken ct = default);
        Task<string?> GetAsync(string key, CancellationToken ct = default);
    }
}
