using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repostores
{
    internal class CachRepository : ICachRepository
    {
        private readonly IDatabase _database;

        public CachRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string key, CancellationToken ct = default)
        {
            var value = await _database.StringGetAsync(key);
            return value.IsNullOrEmpty ? null : value.ToString();
        }
        public async Task SetAsync(string key, string value, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        =>await _database.StringSetAsync(key, value, TimeToLive??TimeSpan.FromDays(1));
    }
}
