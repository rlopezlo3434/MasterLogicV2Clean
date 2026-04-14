using MasterLogicAPIV2.Application.Interfaces.Caching;
using StackExchange.Redis;

namespace MasterLogicAPIV2.Infrastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _database;

        public RedisCacheService(IConnectionMultiplexer multiplexer)
        {
            _database = multiplexer.GetDatabase();
        }

        public async Task<string?> GetStringAsync(string key)
        {
            return await _database.StringGetAsync(key);
        }

        public async Task SetStringAsync(string key, string value, TimeSpan ttl)
        {
            await _database.StringSetAsync(key, value, ttl);
        }

        public async Task RemoveAsync(string key)
        {
            await _database.KeyDeleteAsync(key);
        }
    }
}


