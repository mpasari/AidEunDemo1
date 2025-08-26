using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Interfaces;

public interface IVectorDatabaseService
{
    string DatabaseType { get; }
    string ConnectionString { get; }
    
    Task<bool> InitializeAsync(string collectionName, int vectorDimensions);
    Task<bool> CreateCollectionAsync(string collectionName, int vectorDimensions, Dictionary<string, object>? options = null);
    Task<bool> DeleteCollectionAsync(string collectionName);
    Task<bool> CollectionExistsAsync(string collectionName);
    
    Task<bool> UpsertVectorsAsync(string collectionName, List<VectorRecord> vectors);
    Task<bool> DeleteVectorsAsync(string collectionName, List<string> vectorIds);
    Task<List<VectorRecord>> SearchVectorsAsync(string collectionName, List<double> queryVector, int limit, double minScore = 0.0);
    Task<List<VectorRecord>> SearchVectorsByMetadataAsync(string collectionName, Dictionary<string, object> filters, int limit);
    
    Task<bool> IsHealthyAsync();
    Task<VectorDatabaseStatus> GetStatusAsync();
    Task<Dictionary<string, object>> GetCollectionInfoAsync(string collectionName);
}

public record VectorRecord
{
    public string Id { get; init; } = string.Empty;
    public List<double> Vector { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
    public double? Score { get; init; }
}

public record VectorDatabaseStatus
{
    public bool IsHealthy { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime LastChecked { get; init; }
    public TimeSpan AverageResponseTime { get; init; }
    public int TotalCollections { get; init; }
    public long TotalVectors { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

