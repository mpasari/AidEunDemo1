using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AssistantDemo.Knowledge.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly ILogger<EmbeddingService> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _apiEndpoint;
    private readonly string _modelName;
    
    public string ModelName => _modelName;
    public int MaxTokens => 8191; // OpenAI text-embedding-ada-002 limit
    public int VectorDimensions => 1536; // OpenAI text-embedding-ada-002 dimensions
    
    private readonly List<TimeSpan> _responseTimes = new();
    private int _totalRequests = 0;
    private int _successfulRequests = 0;
    private int _failedRequests = 0;
    
    public EmbeddingService(
        ILogger<EmbeddingService> logger,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClient = httpClient;
        
        _apiKey = _configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");
        _apiEndpoint = _configuration["OpenAI:EmbeddingEndpoint"] ?? "https://api.openai.com/v1/embeddings";
        _modelName = _configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-ada-002";
    }
    
    public async Task<List<double>> GenerateEmbeddingAsync(string text)
    {
        var startTime = DateTime.UtcNow;
        _totalRequests++;
        
        try
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Text cannot be null or empty", nameof(text));
            }
            
            // Truncate text if it exceeds token limit
            var truncatedText = TruncateText(text);
            
            var request = new
            {
                input = truncatedText,
                model = _modelName
            };
            
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
            
            var response = await _httpClient.PostAsync(_apiEndpoint, content);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var embeddingResponse = JsonSerializer.Deserialize<OpenAIEmbeddingResponse>(responseContent);
            
            if (embeddingResponse?.Data?.FirstOrDefault()?.Embedding == null)
            {
                throw new InvalidOperationException("Invalid response from OpenAI API");
            }
            
            var responseTime = DateTime.UtcNow - startTime;
            _responseTimes.Add(responseTime);
            _successfulRequests++;
            
            _logger.LogDebug("Generated embedding for text of length {TextLength} in {ResponseTime}ms", 
                text.Length, responseTime.TotalMilliseconds);
            
            return embeddingResponse.Data.First().Embedding;
        }
        catch (Exception ex)
        {
            _failedRequests++;
            _logger.LogError(ex, "Failed to generate embedding for text of length {TextLength}", text.Length);
            throw;
        }
    }
    
    public async Task<List<List<double>>> GenerateEmbeddingsAsync(List<string> texts)
    {
        var embeddings = new List<List<double>>();
        
        foreach (var text in texts)
        {
            try
            {
                var embedding = await GenerateEmbeddingAsync(text);
                embeddings.Add(embedding);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate embedding for text: {Text}", text.Substring(0, Math.Min(100, text.Length)));
                // Add a zero vector as fallback
                embeddings.Add(new List<double>(new double[VectorDimensions]));
            }
        }
        
        return embeddings;
    }
    
    public async Task<double> CalculateSimilarityAsync(List<double> embedding1, List<double> embedding2)
    {
        if (embedding1.Count != embedding2.Count)
        {
            throw new ArgumentException("Embeddings must have the same dimensions");
        }
        
        // Calculate cosine similarity
        var dotProduct = 0.0;
        var norm1 = 0.0;
        var norm2 = 0.0;
        
        for (int i = 0; i < embedding1.Count; i++)
        {
            dotProduct += embedding1[i] * embedding2[i];
            norm1 += embedding1[i] * embedding1[i];
            norm2 += embedding2[i] * embedding2[i];
        }
        
        norm1 = Math.Sqrt(norm1);
        norm2 = Math.Sqrt(norm2);
        
        if (norm1 == 0 || norm2 == 0)
        {
            return 0.0;
        }
        
        return dotProduct / (norm1 * norm2);
    }
    
    public async Task<List<double>> CalculateSimilaritiesAsync(List<double> queryEmbedding, List<List<double>> embeddings)
    {
        var similarities = new List<double>();
        
        foreach (var embedding in embeddings)
        {
            var similarity = await CalculateSimilarityAsync(queryEmbedding, embedding);
            similarities.Add(similarity);
        }
        
        return similarities;
    }
    
    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            // Simple health check - try to generate a minimal embedding
            var testEmbedding = await GenerateEmbeddingAsync("test");
            return testEmbedding.Count == VectorDimensions;
        }
        catch
        {
            return false;
        }
    }
    
    public async Task<EmbeddingServiceStatus> GetStatusAsync()
    {
        var averageResponseTime = _responseTimes.Count > 0 
            ? TimeSpan.FromMilliseconds(_responseTimes.Average(t => t.TotalMilliseconds))
            : TimeSpan.Zero;
        
        var successRate = _totalRequests > 0 
            ? (double)_successfulRequests / _totalRequests 
            : 0.0;
        
        return new EmbeddingServiceStatus
        {
            IsHealthy = await IsHealthyAsync(),
            Status = await IsHealthyAsync() ? "Healthy" : "Unhealthy",
            LastChecked = DateTime.UtcNow,
            AverageResponseTime = averageResponseTime,
            TotalRequests = _totalRequests,
            SuccessfulRequests = _successfulRequests,
            FailedRequests = _failedRequests,
            SuccessRate = successRate,
            Metadata = new Dictionary<string, object>
            {
                ["modelName"] = _modelName,
                ["maxTokens"] = MaxTokens,
                ["vectorDimensions"] = VectorDimensions,
                ["apiEndpoint"] = _apiEndpoint
            }
        };
    }
    
    private string TruncateText(string text)
    {
        // Simple truncation - in production, you'd want proper tokenization
        if (text.Length <= MaxTokens * 4) // Rough estimate: 4 chars per token
        {
            return text;
        }
        
        var truncated = text.Substring(0, MaxTokens * 4);
        _logger.LogWarning("Text truncated from {OriginalLength} to {TruncatedLength} characters", 
            text.Length, truncated.Length);
        
        return truncated;
    }
    
    // OpenAI API response models
    private class OpenAIEmbeddingResponse
    {
        public List<OpenAIEmbeddingData> Data { get; set; } = new();
        public string Model { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public OpenAIUsage Usage { get; set; } = new();
    }
    
    private class OpenAIEmbeddingData
    {
        public List<double> Embedding { get; set; } = new();
        public int Index { get; set; }
        public string Object { get; set; } = string.Empty;
    }
    
    private class OpenAIUsage
    {
        public int PromptTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}

