using AssistantDemo.AI.Models;

namespace AssistantDemo.AI.Interfaces;

/// <summary>
/// Interface for AI model registry service
/// </summary>
public interface IAIModelRegistryService
{
    /// <summary>
    /// Get the best model for a specific purpose
    /// </summary>
    Task<AIModelInfo?> GetBestModelForPurposeAsync(string purpose, string? preferredProvider = null);
    
    /// <summary>
    /// Get a model by its name
    /// </summary>
    Task<AIModelInfo?> GetModelByNameAsync(string modelName);
    
    /// <summary>
    /// Get all models from a specific provider
    /// </summary>
    Task<List<AIModelInfo>> GetModelsByProviderAsync(string providerName);
    
    /// <summary>
    /// Get all models that support a specific purpose
    /// </summary>
    Task<List<AIModelInfo>> GetModelsByPurposeAsync(string purpose);
    
    /// <summary>
    /// Get all available purposes
    /// </summary>
    Task<List<string>> GetAvailablePurposesAsync();
    
    /// <summary>
    /// Get all available providers
    /// </summary>
    Task<List<string>> GetAvailableProvidersAsync();
    
    /// <summary>
    /// Check if a model is available
    /// </summary>
    Task<bool> IsModelAvailableAsync(string modelName);
    
    /// <summary>
    /// Calculate the cost for using a model
    /// </summary>
    Task<decimal> GetModelCostAsync(string modelName, int inputTokens, int outputTokens = 0);
    
    /// <summary>
    /// Get model capabilities
    /// </summary>
    Task<Dictionary<string, object>> GetModelCapabilitiesAsync(string modelName);
}
