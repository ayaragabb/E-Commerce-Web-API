using ECommerce.Domain.Contract;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class CachRepository : ICachRepository
    {
        private readonly IDatabase _database;
        public CachRepository(IConnectionMultiplexer connection) 
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cachKey)
        {
            var cachValue = await _database.StringGetAsync(cachKey);

            return cachValue.IsNullOrEmpty?null: cachValue.ToString();
        }

        public async Task SetAsync(string cachKey, string cachValue, TimeSpan timeToLive)
        {
            await _database.StringSetAsync(cachKey, cachValue, timeToLive);
        }
    }
}
