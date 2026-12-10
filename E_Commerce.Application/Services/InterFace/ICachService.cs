using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services.InterFace
{
    public interface ICachService
    {
        Task SetAsync(string key, object value, TimeSpan? TimeToLive = null, CancellationToken ct = default);
        Task<string?> GetAsync(string key, CancellationToken ct = default);
    }
}
