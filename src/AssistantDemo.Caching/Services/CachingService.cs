using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace AssistantDemo.Caching.Services;

/// <summary>
/// Multi-level caching service implementation
/// </summary>
public class CachingService : ICachingService
{
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<CachingService> _logger;
    private readonly CachingOptions _options;
    
    private readonly Dictionary<string, long> _hitCounts = new();
    private readonly Dictionary<string, long> _missCounts = new();
    
    public CachingService(
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<CachingService> logger,
        IOptions<CachingOptions> options)
    {
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _logger = logger;
        _options = options.Value;
    }
    
    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            // Try memory cache first
            if (_memoryCache.TryGetValue(key, out var memoryValue))
            {
                IncrementHitCount("memory");
                _logger.LogDebug("Cache hit in memory for key: {Key}", key);
                return (T)memoryValue;
            }
            
            // Try distributed cache
            var distributedValue = await _distributedCache.GetStringAsync(key);
            if (!string.IsNullOrEmpty(distributedValue))
            {
                IncrementHitCount("redis");
                _logger.LogDebug("Cache hit in Redis for key: {Key}", key);
                
                try
                {
                    var result = JsonSerializer.Deserialize<T>(distributedValue);
                    
                    // Cache in memory for faster subsequent access
                    var memoryOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = _options.MemoryCacheExpiration,
                        SlidingExpiration = _options.MemoryCacheSlidingExpiration
                    };
                    _memoryCache.Set(key, result, memoryOptions);
                    
                    return result;
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize cached value for key: {Key}", key);
                    await _distributedCache.RemoveAsync(key);
                }
            }
            
            IncrementMissCount("all");
            _logger.LogDebug("Cache miss for key: {Key}", key);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting value from cache for key: {Key}", key);
            return default;
        }
    }
    
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        try
        {
            var expirationTime = expiration ?? _options.DefaultExpiration;
            
            // Set in memory cache
            var memoryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime,
                SlidingExpiration = _options.MemoryCacheSlidingExpiration
            };
            _memoryCache.Set(key, value, memoryOptions);
            
            // Set in distributed cache
            var jsonValue = JsonSerializer.Serialize(value);
            var distributedOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime,
                SlidingExpiration = _options.RedisCacheSlidingExpiration
            };
            await _distributedCache.SetStringAsync(key, jsonValue, distributedOptions);
            
            _logger.LogDebug("Cached value for key: {Key} with expiration: {Expiration}", key, expirationTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting value in cache for key: {Key}", key);
        }
    }
    
    public async Task RemoveAsync(string key)
    {
        try
        {
            _memoryCache.Remove(key);
            await _distributedCache.RemoveAsync(key);
            
            _logger.LogDebug("Removed cache entry for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache entry for key: {Key}", key);
        }
    }
    
    public async Task<bool> ExistsAsync(string key)
    {
        try
        {
            if (_memoryCache.TryGetValue(key, out _))
                return true;
                
            var distributedValue = await _distributedCache.GetStringAsync(key);
            return !string.IsNullOrEmpty(distributedValue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache existence for key: {Key}", key);
            return false;
        }
    }
    
    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
    {
        var cachedValue = await GetAsync<T>(key);
        if (cachedValue != null)
            return cachedValue;
        
        var newValue = await factory();
        await SetAsync(key, newValue, expiration);
        return newValue;
    }
    
    public async Task<Dictionary<string, T?>> GetMultipleAsync<T>(IEnumerable<string> keys)
    {
        var result = new Dictionary<string, T?>();
        var tasks = keys.Select(async key => new { Key = key, Value = await GetAsync<T>(key) });
        
        var results = await Task.WhenAll(tasks);
        foreach (var item in results)
        {
            result[item.Key] = item.Value;
        }
        
        return result;
    }
    
    public async Task SetMultipleAsync<T>(Dictionary<string, T> keyValuePairs, TimeSpan? expiration = null)
    {
        var tasks = keyValuePairs.Select(kvp => SetAsync(kvp.Key, kvp.Value, expiration));
        await Task.WhenAll(tasks);
    }
    
    public async Task RemoveMultipleAsync(IEnumerable<string> keys)
    {
        var tasks = keys.Select(key => RemoveAsync(key));
        await Task.WhenAll(tasks);
    }
    
    public async Task ClearAsync()
    {
        try
        {
            // Clear memory cache
            if (_memoryCache is MemoryCache memoryCache)
            {
                memoryCache.Compact(1.0);
            }
            
            // Clear Redis cache (this is a simplified approach)
            // In production, you might want to use a more sophisticated approach
            _logger.LogInformation("Cleared memory cache");
            
            // Note: Redis doesn't have a simple "clear all" method
            // You might want to implement pattern-based deletion or use database selection
            _logger.LogInformation("Redis cache clear not implemented - use pattern-based deletion");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cache");
        }
    }
    
    public async Task<CacheStatistics> GetStatisticsAsync()
    {
        var stats = new CacheStatistics
        {
            HitCount = _hitCounts.Values.Sum(),
            MissCount = _missCounts.Values.Sum(),
            ProviderStats = new Dictionary<string, long>(_hitCounts)
        };
        
        // Get Redis statistics if available
        try
        {
            // This is a simplified approach - in production you might want to use Redis INFO command
            stats.ProviderStats["redis"] = 0; // Placeholder
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not retrieve Redis statistics");
        }
        
        return await Task.FromResult(stats);
    }
    
    public async Task<IEnumerable<string>> GetKeysByPatternAsync(string pattern)
    {
        // This is a simplified implementation
        // In production, you might want to use Redis SCAN command for pattern matching
        _logger.LogWarning("Pattern-based key retrieval not fully implemented");
        return await Task.FromResult(Enumerable.Empty<string>());
    }
    
    private void IncrementHitCount(string provider)
    {
        lock (_hitCounts)
        {
            if (!_hitCounts.ContainsKey(provider))
                _hitCounts[provider] = 0;
            _hitCounts[provider]++;
        }
    }
    
    private void IncrementMissCount(string provider)
    {
        lock (_missCounts)
        {
            if (!_missCounts.ContainsKey(provider))
                _missCounts[provider] = 0;
            _missCounts[provider]++;
        }
    }
}

/// <summary>
/// Caching configuration options
/// </summary>
public class CachingOptions
{
    public TimeSpan DefaultExpiration { get; set; } = TimeSpan.FromMinutes(30);
    
    public TimeSpan MemoryCacheExpiration { get; set; } = TimeSpan.FromMinutes(10);
    
    public TimeSpan MemoryCacheSlidingExpiration { get; set; } = TimeSpan.FromMinutes(5);
    
    public TimeSpan RedisCacheSlidingExpiration { get; set; } = TimeSpan.FromMinutes(15);
    
    public int MaxMemoryCacheSize { get; set; } = 1000;
    
    public bool EnableCompression { get; set; } = true;
}
