using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Domain.Contracts;

namespace E_Commerce.Application.Services.Classes
{
    internal class CachService(ICachRepository cashRepository) : ICachService
    {
        private readonly ICachRepository _cashRepository = cashRepository;
        public async Task<string?> GetAsync(string key, CancellationToken ct = default)
        =>await _cashRepository.GetAsync(key, ct);

        public Task SetAsync(string key, object value, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {

            var JasonValue = JsonSerializer.Serialize(value, new JsonSerializerOptions
            {
                PropertyNamingPolicy =JsonNamingPolicy.CamelCase
            });
            return _cashRepository.SetAsync(key, JasonValue, TimeToLive, ct:ct);
        }
    }
}
