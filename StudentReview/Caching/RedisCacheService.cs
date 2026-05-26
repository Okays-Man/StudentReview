using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentReview.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly Lazy<IConnectionMultiplexer>? _redisLazy;
        private readonly ILogger<RedisCacheService> _logger;

        private static readonly JsonSerializerOptions _options = new()
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger, Lazy<IConnectionMultiplexer>? redisLazy = null)
        {
            _cache = cache;
            _logger = logger;
            _redisLazy = redisLazy;
        }

        private IConnectionMultiplexer? Redis => _redisLazy?.Value;

        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _cache.GetStringAsync(key, cancellationToken);
                if (data == null) return default;
                return JsonSerializer.Deserialize<T>(data, _options);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis cache Get failure. Falling back to DB.");
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null, string? prefix = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expirationTime ?? TimeSpan.FromHours(2)
                };
                await _cache.SetStringAsync(key, JsonSerializer.Serialize(value, _options), options, cancellationToken);

                var redis = Redis;
                if (!string.IsNullOrEmpty(prefix) && redis != null && redis.IsConnected)
                {
                    var db = redis.GetDatabase();
                    var setKey = CacheKeys.Prefix + "tag_" + prefix;

                    var expirationSpan = options.AbsoluteExpirationRelativeToNow ?? TimeSpan.FromHours(2);
                    var score = DateTimeOffset.UtcNow.Add(expirationSpan).ToUnixTimeSeconds();

                    await db.SortedSetAddAsync(setKey, key, score);

                    var nowScore = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    await db.SortedSetRemoveRangeByScoreAsync(setKey, 0, nowScore);

                    await db.KeyExpireAsync(setKey, expirationSpan);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis cache Set failure. Bypassing cache.");
            }
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try { await _cache.RemoveAsync(key, cancellationToken); }
            catch {  }
        }

        public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            var redis = Redis;
            if (redis == null || !redis.IsConnected) return;

            try
            {
                var db = redis.GetDatabase();
                var setKey = CacheKeys.Prefix + "tag_" + prefix;

                var members = await db.SortedSetRangeByRankAsync(setKey);
                if (members.Length > 0)
                {
                    var redisKeys = members.Select(m => (RedisKey)m.ToString()).ToList();
                    redisKeys.Add(setKey);

                    await db.KeyDeleteAsync(redisKeys.ToArray());
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis bulk remove failed. Continuing normally.");
            }
        }

        public async Task RemoveMultipleAsync(IEnumerable<string> keys, IEnumerable<string> prefixes, CancellationToken cancellationToken = default)
        {
            var redis = Redis;
            if (redis == null || !redis.IsConnected)
            {
                foreach (var key in keys)
                {
                    try { await _cache.RemoveAsync(key, cancellationToken); } catch {}
                }
                return;
            }

            try
            {
                var db = redis.GetDatabase();
                var redisKeys = new HashSet<RedisKey>();

                foreach (var key in keys) redisKeys.Add(key);

                foreach (var prefix in prefixes)
                {
                    var setKey = CacheKeys.Prefix + "tag_" + prefix;
                    var members = await db.SortedSetRangeByRankAsync(setKey);
                    foreach (var member in members)
                    {
                        redisKeys.Add((RedisKey)member.ToString());
                    }
                    redisKeys.Add(setKey);
                }

                if (redisKeys.Count > 0)
                {
                    await db.KeyDeleteAsync(redisKeys.ToArray());
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis bulk remove multiple failed. Continuing normally.");
            }
        }

        public async Task<T?> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expirationTime = null, string? prefix = null, CancellationToken cancellationToken = default)
        {
            var cached = await GetAsync<T>(key, cancellationToken);
            if (cached != null) return cached;

            var result = await factory(cancellationToken);
            if (result != null)
            {
                await SetAsync(key, result, expirationTime, prefix, cancellationToken);
            }

            return result;
        }
    }
}