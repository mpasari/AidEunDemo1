namespace AssistantDemo.Knowledge.Interfaces;

public interface IEmbeddingService
{
    string ModelName { get; }
    int MaxTokens { get; }
    int VectorDimensions { get; }
    
    Task<List<double>> GenerateEmbeddingAsync(string text);
    Task<List<List<double>>> GenerateEmbeddingsAsync(List<string> texts);
    Task<double> CalculateSimilarityAsync(List<double> embedding1, List<double> embedding2);
    Task<List<double>> CalculateSimilaritiesAsync(List<double> queryEmbedding, List<List<double>> embeddings);
    Task<bool> IsHealthyAsync();
    Task<EmbeddingServiceStatus> GetStatusAsync();
}

public record EmbeddingServiceStatus
{
    public bool IsHealthy { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime LastChecked { get; init; }
    public TimeSpan AverageResponseTime { get; init; }
    public int TotalRequests { get; init; }
    public int SuccessfulRequests { get; init; }
    public int FailedRequests { get; init; }
    public double SuccessRate { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

