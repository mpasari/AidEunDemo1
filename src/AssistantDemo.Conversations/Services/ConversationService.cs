using AssistantDemo.Application.DTOs;
using AssistantDemo.AI.Services;
using AssistantDemo.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace AssistantDemo.Conversations.Services;

/// <summary>
/// Implementation of conversation management service
/// </summary>
public class ConversationService : IConversationService
{
    private readonly ILogger<ConversationService> _logger;
    private readonly ISemanticKernelOrchestrator _orchestrator;
    private readonly IExecutionAnalyticsRepository _analyticsRepository;
    
    // In-memory storage for demo purposes - in production, use database
    private readonly Dictionary<Guid, ConversationData> _conversations = new();
    private readonly Dictionary<Guid, List<MessageData>> _messages = new();
    
    public ConversationService(
        ILogger<ConversationService> logger,
        ISemanticKernelOrchestrator orchestrator,
        IExecutionAnalyticsRepository analyticsRepository)
    {
        _logger = logger;
        _orchestrator = orchestrator;
        _analyticsRepository = analyticsRepository;
    }
    
    public async Task<ConversationResponse> CreateConversationAsync(CreateConversationRequest request, Guid userId, string tenantCode)
    {
        try
        {
            var conversationId = Guid.NewGuid();
            var conversation = new ConversationData
            {
                Id = conversationId,
                Title = request.Title,
                Description = request.Description,
                PersonaId = request.PersonaId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow,
                UserId = userId,
                TenantCode = tenantCode,
                Metadata = request.Metadata ?? new Dictionary<string, object>()
            };
            
            _conversations[conversationId] = conversation;
            _messages[conversationId] = new List<MessageData>();
            
            _logger.LogInformation("Created conversation {ConversationId} for user {UserId}", conversationId, userId);
            
            return MapToConversationResponse(conversation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating conversation for user {UserId}", userId);
            throw;
        }
    }
    
    public async Task<ConversationResponse?> GetConversationAsync(Guid conversationId, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                return null;
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                return null;
                
            return MapToConversationResponse(conversation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting conversation {ConversationId} for user {UserId}", conversationId, userId);
            return null;
        }
    }
    
    public async Task<List<ConversationResponse>> GetUserConversationsAsync(Guid userId, string tenantCode, int skip = 0, int take = 50)
    {
        try
        {
            var userConversations = _conversations.Values
                .Where(c => c.UserId == userId && c.TenantCode == tenantCode)
                .OrderByDescending(c => c.LastActivityAt)
                .Skip(skip)
                .Take(take)
                .ToList();
                
            return userConversations.Select(MapToConversationResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting conversations for user {UserId}", userId);
            return new List<ConversationResponse>();
        }
    }
    
    public async Task<ConversationMessageResponse> SendMessageAsync(SendMessageRequest request, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(request.ConversationId, out var conversation))
                throw new InvalidOperationException("Conversation not found");
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                throw new UnauthorizedAccessException("Access denied to conversation");
            
            // Create user message
            var userMessage = new MessageData
            {
                Id = Guid.NewGuid(),
                ConversationId = request.ConversationId,
                Content = request.Content,
                Role = "user",
                CreatedAt = DateTime.UtcNow,
                Metadata = request.Parameters ?? new Dictionary<string, object>()
            };
            
            _messages[request.ConversationId].Add(userMessage);
            
            // Update conversation activity
            conversation.LastActivityAt = DateTime.UtcNow;
            conversation.MessageCount = _messages[request.ConversationId].Count;
            
            // Process message with AI orchestrator
            var orchestratorRequest = new SemanticKernelProcessUserInputRequest
            {
                UserInput = request.Content,
                ConversationId = request.ConversationId.ToString(),
                UserId = userId.ToString(),
                TenantCode = tenantCode,
                Context = new Dictionary<string, object>
                {
                    ["conversation_history"] = GetConversationHistory(request.ConversationId),
                    ["user_preferences"] = new Dictionary<string, object>(),
                    ["available_tools"] = new List<string>()
                }
            };
            
            var orchestratorResponse = await _orchestrator.ProcessUserInputAsync(orchestratorRequest);
            
            // Create assistant response
            var assistantMessage = new MessageData
            {
                Id = Guid.NewGuid(),
                ConversationId = request.ConversationId,
                Content = orchestratorResponse.Response,
                Role = "assistant",
                CreatedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["orchestrator_response"] = orchestratorResponse,
                    ["tools_used"] = orchestratorResponse.ToolsUsed ?? new List<string>(),
                    ["execution_plan"] = orchestratorResponse.ExecutionPlan
                }
            };
            
            _messages[request.ConversationId].Add(assistantMessage);
            conversation.MessageCount = _messages[request.ConversationId].Count;
            
            _logger.LogInformation("Processed message in conversation {ConversationId} for user {UserId}", 
                request.ConversationId, userId);
            
            return MapToMessageResponse(assistantMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message in conversation {ConversationId} for user {UserId}", 
                request.ConversationId, userId);
            throw;
        }
    }
    
    public async Task<List<ConversationMessageResponse>> GetConversationMessagesAsync(Guid conversationId, Guid userId, string tenantCode, int skip = 0, int take = 100)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                return new List<ConversationMessageResponse>();
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                return new List<ConversationMessageResponse>();
                
            if (!_messages.TryGetValue(conversationId, out var messages))
                return new List<ConversationMessageResponse>();
                
            return messages
                .OrderBy(m => m.CreatedAt)
                .Skip(skip)
                .Take(take)
                .Select(MapToMessageResponse)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting messages for conversation {ConversationId}", conversationId);
            return new List<ConversationMessageResponse>();
        }
    }
    
    public async Task<ConversationSummaryResponse> GetConversationSummaryAsync(Guid conversationId, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                throw new InvalidOperationException("Conversation not found");
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                throw new UnauthorizedAccessException("Access denied to conversation");
            
            // Get conversation messages
            var messages = _messages.GetValueOrDefault(conversationId, new List<MessageData>());
            
            // Generate summary using AI orchestrator
            var summaryRequest = new SemanticKernelSummarizeConversationRequest
            {
                ConversationId = conversationId.ToString(),
                Messages = messages.Select(m => new
                {
                    role = m.Role,
                    content = m.Content,
                    timestamp = m.CreatedAt
                }).ToList(),
                MaxLength = 500
            };
            
            var summaryResponse = await _orchestrator.SummarizeConversationAsync(summaryRequest);
            
            // Extract tools used from messages
            var toolsUsed = messages
                .Where(m => m.Metadata.ContainsKey("tools_used"))
                .SelectMany(m => m.Metadata["tools_used"] as List<string> ?? new List<string>())
                .Distinct()
                .ToList();
            
            // Calculate costs and tokens
            var totalCost = messages
                .Where(m => m.Metadata.ContainsKey("orchestrator_response"))
                .Sum(m => 
                {
                    var response = m.Metadata["orchestrator_response"] as SemanticKernelProcessUserInputResponse;
                    return response?.TotalCost ?? 0;
                });
                
            var totalTokens = messages
                .Where(m => m.Metadata.ContainsKey("orchestrator_response"))
                .Sum(m => 
                {
                    var response = m.Metadata["orchestrator_response"] as SemanticKernelProcessUserInputResponse;
                    return response?.TotalTokens ?? 0;
                });
            
            return new ConversationSummaryResponse
            {
                Id = conversationId,
                Title = conversation.Title,
                Summary = summaryResponse.Summary,
                KeyTopics = summaryResponse.KeyTopics ?? new List<string>(),
                ToolsUsed = toolsUsed,
                LastActivityAt = conversation.LastActivityAt ?? conversation.CreatedAt,
                TotalMessages = messages.Count,
                TotalCost = totalCost,
                TotalTokens = totalTokens
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting summary for conversation {ConversationId}", conversationId);
            throw;
        }
    }
    
    public async Task<bool> UpdateConversationTitleAsync(Guid conversationId, string title, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                return false;
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                return false;
                
            conversation.Title = title;
            conversation.UpdatedAt = DateTime.UtcNow;
            
            _logger.LogInformation("Updated title for conversation {ConversationId}", conversationId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating title for conversation {ConversationId}", conversationId);
            return false;
        }
    }
    
    public async Task<bool> ArchiveConversationAsync(Guid conversationId, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                return false;
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                return false;
                
            conversation.Status = "Archived";
            conversation.UpdatedAt = DateTime.UtcNow;
            
            _logger.LogInformation("Archived conversation {ConversationId}", conversationId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error archiving conversation {ConversationId}", conversationId);
            return false;
        }
    }
    
    public async Task<bool> DeleteConversationAsync(Guid conversationId, Guid userId, string tenantCode)
    {
        try
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
                return false;
                
            if (conversation.UserId != userId || conversation.TenantCode != tenantCode)
                return false;
                
            _conversations.Remove(conversationId);
            _messages.Remove(conversationId);
            
            _logger.LogInformation("Deleted conversation {ConversationId}", conversationId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting conversation {ConversationId}", conversationId);
            return false;
        }
    }
    
    public async Task<List<ConversationResponse>> SearchConversationsAsync(string query, Guid userId, string tenantCode, int skip = 0, int take = 50)
    {
        try
        {
            var userConversations = _conversations.Values
                .Where(c => c.UserId == userId && c.TenantCode == tenantCode)
                .Where(c => c.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                           c.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) == true)
                .OrderByDescending(c => c.LastActivityAt)
                .Skip(skip)
                .Take(take)
                .ToList();
                
            return userConversations.Select(MapToConversationResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching conversations for user {UserId}", userId);
            return new List<ConversationResponse>();
        }
    }
    
    public async Task<Dictionary<string, object>> GetConversationAnalyticsAsync(Guid userId, string tenantCode, DateTime startDate, DateTime endDate)
    {
        try
        {
            var userConversations = _conversations.Values
                .Where(c => c.UserId == userId && c.TenantCode == tenantCode &&
                           c.CreatedAt >= startDate && c.CreatedAt <= endDate)
                .ToList();
                
            var analytics = new Dictionary<string, object>
            {
                ["total_conversations"] = userConversations.Count,
                ["total_messages"] = userConversations.Sum(c => c.MessageCount),
                ["average_messages_per_conversation"] = userConversations.Any() ? 
                    (double)userConversations.Sum(c => c.MessageCount) / userConversations.Count : 0,
                ["most_active_day"] = userConversations
                    .GroupBy(c => c.CreatedAt.Date)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key.ToString() ?? "N/A",
                ["conversation_status_distribution"] = userConversations
                    .GroupBy(c => c.Status)
                    .ToDictionary(g => g.Key, g => g.Count())
            };
            
            return analytics;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting analytics for user {UserId}", userId);
            return new Dictionary<string, object>();
        }
    }
    
    private List<Dictionary<string, object>> GetConversationHistory(Guid conversationId)
    {
        if (!_messages.TryGetValue(conversationId, out var messages))
            return new List<Dictionary<string, object>>();
            
        return messages
            .OrderBy(m => m.CreatedAt)
            .Select(m => new Dictionary<string, object>
            {
                ["role"] = m.Role,
                ["content"] = m.Content,
                ["timestamp"] = m.CreatedAt
            })
            .ToList();
    }
    
    private ConversationResponse MapToConversationResponse(ConversationData conversation)
    {
        return new ConversationResponse
        {
            Id = conversation.Id,
            Title = conversation.Title,
            Description = conversation.Description,
            Status = conversation.Status,
            CreatedAt = conversation.CreatedAt,
            LastActivityAt = conversation.LastActivityAt,
            PersonaId = conversation.PersonaId,
            MessageCount = conversation.MessageCount,
            Metadata = conversation.Metadata
        };
    }
    
    private ConversationMessageResponse MapToMessageResponse(MessageData message)
    {
        return new ConversationMessageResponse
        {
            Id = message.Id,
            ConversationId = message.ConversationId,
            Content = message.Content,
            Role = message.Role,
            ToolName = message.Metadata.GetValueOrDefault("tool_name") as string,
            ToolResult = message.Metadata.GetValueOrDefault("tool_result") as string,
            CreatedAt = message.CreatedAt,
            Metadata = message.Metadata
        };
    }
}

// Internal data models
internal class ConversationData
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PersonaId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public Guid UserId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public int MessageCount { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

internal class MessageData
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}
