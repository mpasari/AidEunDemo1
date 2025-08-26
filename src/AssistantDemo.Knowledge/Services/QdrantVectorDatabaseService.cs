using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace AssistantDemo.Knowledge.Services;

public class QdrantVectorDatabaseService : IVectorDatabaseService
{
    private readonly ILogger<QdrantVectorDatabaseService> _logger;
    private readonly IConfiguration _configuration;
    private readonly QdrantClient _client;
    private readonly string _host;
    private readonly int _port;
    
    public string DatabaseType => "qdrant";
    public string ConnectionString => $"{_host}:{_port}";
    
    public QdrantVectorDatabaseService(
        ILogger<QdrantVectorDatabaseService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        
        _host = _configuration["Qdrant:Host"] ?? "localhost";
        _port = int.TryParse(_configuration["Qdrant:Port"], out var port) ? port : 6334;
        
        var channel = GrpcChannel.ForAddress($"http://{_host}:{_port}");
        _client = new QdrantClient(channel);
        
        _logger.LogInformation("Initialized Qdrant client for {Host}:{Port}", _host, _port);
    }
    
    public async Task<bool> InitializeAsync(string collectionName, int vectorDimensions)
    {
        try
        {
            var exists = await CollectionExistsAsync(collectionName);
            if (!exists)
            {
                var success = await CreateCollectionAsync(collectionName, vectorDimensions);
                if (success)
                {
                    _logger.LogInformation("Initialized collection {CollectionName} with {Dimensions} dimensions", 
                        collectionName, vectorDimensions);
                }
                return success;
            }
            
            _logger.LogInformation("Collection {CollectionName} already exists", collectionName);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize collection {CollectionName}", collectionName);
            return false;
        }
    }
    
    public async Task<bool> CreateCollectionAsync(string collectionName, int vectorDimensions, Dictionary<string, object>? options = null)
    {
        try
        {
            var collectionInfo = new CreateCollection
            {
                CollectionName = collectionName,
                VectorsConfig = new VectorsConfig
                {
                    Params = new VectorParams
                    {
                        Size = (ulong)vectorDimensions,
                        Distance = Distance.Cosine
                    }
                }
            };
            
            // Add optional parameters
            if (options != null)
            {
                if (options.TryGetValue("onDisk", out var onDisk) && onDisk is bool onDiskValue)
                {
                    collectionInfo.OnDiskPayload = onDiskValue;
                }
                
                if (options.TryGetValue("hnswM", out var hnswM) && hnswM is int hnswMValue)
                {
                    collectionInfo.HnswConfig = new HnswConfigDiff
                    {
                        M = (ulong)hnswMValue
                    };
                }
            }
            
            await _client.CreateCollectionAsync(collectionName, collectionInfo);
            
            _logger.LogInformation("Successfully created collection {CollectionName} with {Dimensions} dimensions", 
                collectionName, vectorDimensions);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create collection {CollectionName}", collectionName);
            return false;
        }
    }
    
    public async Task<bool> DeleteCollectionAsync(string collectionName)
    {
        try
        {
            await _client.DeleteCollectionAsync(collectionName);
            _logger.LogInformation("Successfully deleted collection {CollectionName}", collectionName);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete collection {CollectionName}", collectionName);
            return false;
        }
    }
    
    public async Task<bool> CollectionExistsAsync(string collectionName)
    {
        try
        {
            var collections = await _client.ListCollectionsAsync();
            return collections.Collections.Any(c => c.Name == collectionName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check if collection {CollectionName} exists", collectionName);
            return false;
        }
    }
    
    public async Task<bool> UpsertVectorsAsync(string collectionName, List<VectorRecord> vectors)
    {
        try
        {
            var points = vectors.Select(v => new PointStruct
            {
                Id = new PointId { Uuid = v.Id },
                Vectors = new Vectors
                {
                    Vector = new Vector
                    {
                        Data = { v.Vector }
                    }
                },
                Payload = v.Metadata.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToString())
            }).ToList();
            
            var upsertRequest = new UpsertPoints
            {
                CollectionName = collectionName,
                Points = { points }
            };
            
            await _client.UpsertAsync(collectionName, upsertRequest);
            
            _logger.LogDebug("Successfully upserted {Count} vectors to collection {CollectionName}", 
                vectors.Count, collectionName);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upsert {Count} vectors to collection {CollectionName}", 
                vectors.Count, collectionName);
            return false;
        }
    }
    
    public async Task<bool> DeleteVectorsAsync(string collectionName, List<string> vectorIds)
    {
        try
        {
            var pointIds = vectorIds.Select(id => new PointId { Uuid = id }).ToList();
            
            var deleteRequest = new DeletePoints
            {
                CollectionName = collectionName,
                Points = { pointIds }
            };
            
            await _client.DeleteAsync(collectionName, deleteRequest);
            
            _logger.LogDebug("Successfully deleted {Count} vectors from collection {CollectionName}", 
                vectorIds.Count, collectionName);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete {Count} vectors from collection {CollectionName}", 
                vectorIds.Count, collectionName);
            return false;
        }
    }
    
    public async Task<List<VectorRecord>> SearchVectorsAsync(string collectionName, List<double> queryVector, int limit, double minScore = 0.0)
    {
        try
        {
            var searchRequest = new SearchPoints
            {
                CollectionName = collectionName,
                Vector = new Vector { Data = { queryVector } },
                Limit = (ulong)limit,
                WithPayload = true,
                WithVectors = false,
                ScoreThreshold = minScore
            };
            
            var searchResults = await _client.SearchAsync(collectionName, searchRequest);
            
            var results = searchResults.Result.Select(r => new VectorRecord
            {
                Id = r.Id.Uuid,
                Vector = new List<double>(), // Not returned in search results
                Metadata = r.Payload.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value),
                Score = r.Score
            }).ToList();
            
            _logger.LogDebug("Found {Count} vectors in collection {CollectionName} with min score {MinScore}", 
                results.Count, collectionName, minScore);
            
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search vectors in collection {CollectionName}", collectionName);
            return new List<VectorRecord>();
        }
    }
    
    public async Task<List<VectorRecord>> SearchVectorsByMetadataAsync(string collectionName, Dictionary<string, object> filters, int limit)
    {
        try
        {
            var filterConditions = new List<Condition>();
            
            foreach (var filter in filters)
            {
                var condition = new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = filter.Key,
                        Match = new Match
                        {
                            Text = filter.Value.ToString()
                        }
                    }
                };
                filterConditions.Add(condition);
            }
            
            var filterRequest = new Filter
            {
                Must = { filterConditions }
            };
            
            var searchRequest = new SearchPoints
            {
                CollectionName = collectionName,
                Filter = filterRequest,
                Limit = (ulong)limit,
                WithPayload = true,
                WithVectors = false
            };
            
            var searchResults = await _client.SearchAsync(collectionName, searchRequest);
            
            var results = searchResults.Result.Select(r => new VectorRecord
            {
                Id = r.Id.Uuid,
                Vector = new List<double>(),
                Metadata = r.Payload.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value),
                Score = r.Score
            }).ToList();
            
            _logger.LogDebug("Found {Count} vectors in collection {CollectionName} using metadata filters", 
                results.Count, collectionName);
            
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search vectors by metadata in collection {CollectionName}", collectionName);
            return new List<VectorRecord>();
        }
    }
    
    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            var collections = await _client.ListCollectionsAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public async Task<VectorDatabaseStatus> GetStatusAsync()
    {
        try
        {
            var collections = await _client.ListCollectionsAsync();
            var totalVectors = 0L;
            
            foreach (var collection in collections.Collections)
            {
                var info = await _client.GetCollectionInfoAsync(collection.Name);
                totalVectors += (long)info.Result.VectorsCount;
            }
            
            return new VectorDatabaseStatus
            {
                IsHealthy = await IsHealthyAsync(),
                Status = await IsHealthyAsync() ? "Healthy" : "Unhealthy",
                LastChecked = DateTime.UtcNow,
                AverageResponseTime = TimeSpan.Zero, // Would need to track this
                TotalCollections = collections.Collections.Count,
                TotalVectors = totalVectors,
                Metadata = new Dictionary<string, object>
                {
                    ["host"] = _host,
                    ["port"] = _port,
                    ["databaseType"] = DatabaseType
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get vector database status");
            return new VectorDatabaseStatus
            {
                IsHealthy = false,
                Status = "Error",
                LastChecked = DateTime.UtcNow,
                TotalCollections = 0,
                TotalVectors = 0
            };
        }
    }
    
    public async Task<Dictionary<string, object>> GetCollectionInfoAsync(string collectionName)
    {
        try
        {
            var info = await _client.GetCollectionInfoAsync(collectionName);
            
            return new Dictionary<string, object>
            {
                ["name"] = collectionName,
                ["vectorsCount"] = info.Result.VectorsCount,
                ["pointsCount"] = info.Result.PointsCount,
                ["segmentsCount"] = info.Result.SegmentsCount,
                ["config"] = new Dictionary<string, object>
                {
                    ["vectorSize"] = info.Result.Config.Params.Size,
                    ["distance"] = info.Result.Config.Params.Distance.ToString()
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get collection info for {CollectionName}", collectionName);
            return new Dictionary<string, object>();
        }
    }
}

