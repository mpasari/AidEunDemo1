namespace AssistantDemo.Caching.Services;

/// <summary>
/// Interface for caching service with multi-level caching support
/// </summary>
public interface ICachingService
{
    /// <summary>
    /// Get value from cache
    /// </summary>
    Task<T?> GetAsync<T>(string key);
    
    /// <summary>
    /// Set value in cache
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
    
    /// <summary>
    /// Remove value from cache
    /// </summary>
    Task RemoveAsync(string key);
    
    /// <summary>
    /// Check if key exists in cache
    /// </summary>
    Task<bool> ExistsAsync(string key);
    
    /// <summary>
    /// Get or set value with factory function
    /// </summary>
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);
    
    /// <summary>
    /// Get multiple values from cache
    /// </summary>
    Task<Dictionary<string, T?>> GetMultipleAsync<T>(IEnumerable<string> keys);
    
    /// <summary>
    /// Set multiple values in cache
    /// </summary>
    Task SetMultipleAsync<T>(Dictionary<string, T> keyValuePairs, TimeSpan? expiration = null);
    
    /// <summary>
    /// Remove multiple keys from cache
    /// </summary>
    Task RemoveMultipleAsync(IEnumerable<string> keys);
    
    /// <summary>
    /// Clear all cache
    /// </summary>
    Task ClearAsync();
    
    /// <summary>
    /// Get cache statistics
    /// </summary>
    Task<CacheStatistics> GetStatisticsAsync();
    
    /// <summary>
    /// Get cache keys by pattern
    /// </summary>
    Task<IEnumerable<string>> GetKeysByPatternAsync(string pattern);
}

/// <summary>
/// Cache statistics
/// </summary>
public class CacheStatistics
{
    public long TotalKeys { get; set; }
    
    public long MemoryUsage { get; set; }
    
    public long HitCount { get; set; }
    
    public long MissCount { get; set; }
    
    public double HitRate => TotalRequests > 0 ? (double)HitCount / TotalRequests : 0;
    
    public long TotalRequests => HitCount + MissCount;
    
    public Dictionary<string, long> ProviderStats { get; set; } = new();
}
