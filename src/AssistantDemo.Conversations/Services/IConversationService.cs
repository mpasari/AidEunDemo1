using AssistantDemo.Application.DTOs;

namespace AssistantDemo.Conversations.Services;

/// <summary>
/// Interface for conversation management service
/// </summary>
public interface IConversationService
{
    /// <summary>
    /// Create a new conversation
    /// </summary>
    Task<ConversationResponse> CreateConversationAsync(CreateConversationRequest request, Guid userId, string tenantCode);
    
    /// <summary>
    /// Get conversation by ID
    /// </summary>
    Task<ConversationResponse?> GetConversationAsync(Guid conversationId, Guid userId, string tenantCode);
    
    /// <summary>
    /// Get user's conversations
    /// </summary>
    Task<List<ConversationResponse>> GetUserConversationsAsync(Guid userId, string tenantCode, int skip = 0, int take = 50);
    
    /// <summary>
    /// Send a message in a conversation
    /// </summary>
    Task<ConversationMessageResponse> SendMessageAsync(SendMessageRequest request, Guid userId, string tenantCode);
    
    /// <summary>
    /// Get conversation messages
    /// </summary>
    Task<List<ConversationMessageResponse>> GetConversationMessagesAsync(Guid conversationId, Guid userId, string tenantCode, int skip = 0, int take = 100);
    
    /// <summary>
    /// Get conversation summary
    /// </summary>
    Task<ConversationSummaryResponse> GetConversationSummaryAsync(Guid conversationId, Guid userId, string tenantCode);
    
    /// <summary>
    /// Update conversation title
    /// </summary>
    Task<bool> UpdateConversationTitleAsync(Guid conversationId, string title, Guid userId, string tenantCode);
    
    /// <summary>
    /// Archive conversation
    /// </summary>
    Task<bool> ArchiveConversationAsync(Guid conversationId, Guid userId, string tenantCode);
    
    /// <summary>
    /// Delete conversation
    /// </summary>
    Task<bool> DeleteConversationAsync(Guid conversationId, Guid userId, string tenantCode);
    
    /// <summary>
    /// Search conversations
    /// </summary>
    Task<List<ConversationResponse>> SearchConversationsAsync(string query, Guid userId, string tenantCode, int skip = 0, int take = 50);
    
    /// <summary>
    /// Get conversation analytics
    /// </summary>
    Task<Dictionary<string, object>> GetConversationAnalyticsAsync(Guid userId, string tenantCode, DateTime startDate, DateTime endDate);
}
