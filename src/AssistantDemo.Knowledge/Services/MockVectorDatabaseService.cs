using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Knowledge.Services;

public class MockVectorDatabaseService : IVectorDatabaseService
{
    private readonly ILogger<MockVectorDatabaseService> _logger;
    
    public string DatabaseType => "mock";
    public string ConnectionString => "mock://localhost";
    
    public MockVectorDatabaseService(ILogger<MockVectorDatabaseService> logger)
    {
        _logger = logger;
        _logger.LogInformation("Initialized Mock Vector Database Service");
    }
    
    public async Task<bool> InitializeAsync(string collectionName, int vectorDimensions)
    {
        _logger.LogInformation("Mock: Initializing collection {CollectionName} with {Dimensions} dimensions", collectionName, vectorDimensions);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<bool> CreateCollectionAsync(string collectionName, int vectorDimensions, Dictionary<string, object>? options = null)
    {
        _logger.LogInformation("Mock: Creating collection {CollectionName} with {Dimensions} dimensions", collectionName, vectorDimensions);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<bool> DeleteCollectionAsync(string collectionName)
    {
        _logger.LogInformation("Mock: Deleting collection {CollectionName}", collectionName);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<bool> CollectionExistsAsync(string collectionName)
    {
        _logger.LogInformation("Mock: Checking if collection {CollectionName} exists", collectionName);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<bool> UpsertVectorsAsync(string collectionName, List<VectorRecord> vectors)
    {
        _logger.LogInformation("Mock: Upserting {Count} vectors to collection {CollectionName}", vectors.Count, collectionName);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<bool> DeleteVectorsAsync(string collectionName, List<string> vectorIds)
    {
        _logger.LogInformation("Mock: Deleting {Count} vectors from collection {CollectionName}", vectorIds.Count, collectionName);
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<List<VectorRecord>> SearchVectorsAsync(string collectionName, List<double> queryVector, int limit, double minScore = 0.0)
    {
        _logger.LogInformation("Mock: Searching vectors in collection {CollectionName} with limit {Limit} and min score {MinScore}", collectionName, limit, minScore);
        await Task.Delay(10); // Simulate async operation
        
        // Return mock results
        return new List<VectorRecord>
        {
            new VectorRecord
            {
                Id = Guid.NewGuid().ToString(),
                Vector = queryVector,
                Metadata = new Dictionary<string, object> { ["mock"] = true },
                Score = 0.95
            }
        };
    }
    
    public async Task<List<VectorRecord>> SearchVectorsByMetadataAsync(string collectionName, Dictionary<string, object> filters, int limit)
    {
        _logger.LogInformation("Mock: Searching vectors by metadata in collection {CollectionName} with limit {Limit}", collectionName, limit);
        await Task.Delay(10); // Simulate async operation
        
        // Return mock results
        return new List<VectorRecord>
        {
            new VectorRecord
            {
                Id = Guid.NewGuid().ToString(),
                Vector = new List<double> { 0.1, 0.2, 0.3 },
                Metadata = filters,
                Score = 0.85
            }
        };
    }
    
    public async Task<bool> IsHealthyAsync()
    {
        _logger.LogInformation("Mock: Health check");
        await Task.Delay(10); // Simulate async operation
        return true;
    }
    
    public async Task<VectorDatabaseStatus> GetStatusAsync()
    {
        _logger.LogInformation("Mock: Getting status");
        await Task.Delay(10); // Simulate async operation
        
        return new VectorDatabaseStatus
        {
            IsHealthy = true,
            Status = "Mock Service Running",
            LastChecked = DateTime.UtcNow,
            AverageResponseTime = TimeSpan.FromMilliseconds(10),
            TotalCollections = 1,
            TotalVectors = 100,
            Metadata = new Dictionary<string, object> { ["mock"] = true }
        };
    }
    
    public async Task<Dictionary<string, object>> GetCollectionInfoAsync(string collectionName)
    {
        _logger.LogInformation("Mock: Getting collection info for {CollectionName}", collectionName);
        await Task.Delay(10); // Simulate async operation
        
        return new Dictionary<string, object>
        {
            ["name"] = collectionName,
            ["vectorCount"] = 100,
            ["dimensions"] = 1536,
            ["status"] = "active",
            ["mock"] = true
        };
    }
}






