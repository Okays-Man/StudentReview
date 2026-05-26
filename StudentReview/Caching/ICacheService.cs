namespace StudentReview.Caching
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
        Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null, string? prefix = null, CancellationToken cancellationToken = default);
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
        Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
        Task RemoveMultipleAsync(IEnumerable<string> keys, IEnumerable<string> prefixes, CancellationToken cancellationToken = default);
        Task<T?> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expirationTime = null, string? prefix = null, CancellationToken cancellationToken = default);
    }
}