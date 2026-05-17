using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class CachService : ICachService
    {
        private readonly ICachRepository _cachRepository;

        public CachService(ICachRepository cachRepository) 
        {
            _cachRepository = cachRepository;
        }
        public async Task<string?> GetAsync(string cachKey)
        {
           return await _cachRepository.GetAsync(cachKey);
 
        }

    
        public async Task setAsync(string cachKey, object value, TimeSpan timeToLive)
        {
            var cachValue = JsonSerializer.Serialize(value,
                new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase}); // keys back from DB or cach be CamelCase 
            await _cachRepository.SetAsync(cachKey,cachValue , timeToLive);
        }
    }
}
