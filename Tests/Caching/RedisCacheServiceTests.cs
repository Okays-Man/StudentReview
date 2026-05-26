using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;
using StackExchange.Redis;
using StudentReview.Caching;
using Xunit;

namespace StudentReview.Tests.Caching
{
    public class RedisCacheServiceTests
    {
        private readonly Mock<IDistributedCache> _distributedCacheMock = new();
        private readonly Mock<IConnectionMultiplexer> _redisMultiplexerMock = new();
        private readonly Mock<IDatabase> _redisDatabaseMock = new();
        private readonly Mock<ILogger<RedisCacheService>> _loggerMock = new();
        private readonly RedisCacheService _cacheService;

        public RedisCacheServiceTests()
        {
            _redisMultiplexerMock.Setup(m => m.IsConnected).Returns(true);
            _redisMultiplexerMock.Setup(m => m.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                                 .Returns(_redisDatabaseMock.Object);

            var lazyRedis = new Lazy<IConnectionMultiplexer>(() => _redisMultiplexerMock.Object);

            _cacheService = new RedisCacheService(
                _distributedCacheMock.Object,
                _loggerMock.Object,
                lazyRedis);
        }

        [Fact]
        public async Task GetAsync_WhenCacheHit_ReturnsDeserializedObject()
        {
            string key = "test_key";
            var expectedValue = new TestValue { Name = "Calculus", Score = 95.5m };
            string jsonString = JsonSerializer.Serialize(expectedValue);
            byte[] encodedBytes = Encoding.UTF8.GetBytes(jsonString);

            _distributedCacheMock.Setup(c => c.GetAsync(key, It.IsAny<CancellationToken>()))
                                 .ReturnsAsync(encodedBytes);

            var result = await _cacheService.GetAsync<TestValue>(key);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Calculus");
            result.Score.Should().Be(95.5m);
        }

        [Fact]
        public async Task GetAsync_WhenCacheMiss_ReturnsDefault()
        {
            _distributedCacheMock.Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                                 .ReturnsAsync((byte[]?)null);

            var result = await _cacheService.GetAsync<TestValue>("non_existent_key");

            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAsync_WhenRedisThrowsException_ReturnsDefault_AndLogsWarning()
        {
            _distributedCacheMock.Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                                 .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "Redis offline"));

            var result = await _cacheService.GetAsync<TestValue>("any_key");

            result.Should().BeNull();
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Redis cache Get failure")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task SetAsync_WithPrefix_SavesToCache_AndAddsToTagSetInRedis()
        {
            string key = "student_123";
            var value = new TestValue { Name = "Aarav" };
            string prefix = "student_";

            await _cacheService.SetAsync(key, value, TimeSpan.FromMinutes(10), prefix);

            _distributedCacheMock.Verify(
                c => c.SetAsync(
                    key,
                    It.IsAny<byte[]>(),
                    It.Is<DistributedCacheEntryOptions>(o => o.AbsoluteExpirationRelativeToNow == TimeSpan.FromMinutes(10)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _redisDatabaseMock.Verify(
                db => db.SortedSetAddAsync(
                    (RedisKey)(CacheKeys.Prefix + "tag_" + prefix),
                    (RedisValue)key,
                    It.IsAny<double>(),
                    SortedSetWhen.Always,
                    CommandFlags.None),
                Times.Once);
        }

        private class TestValue
        {
            public string Name { get; set; } = string.Empty;
            public decimal Score { get; set; }
        }
    }
}