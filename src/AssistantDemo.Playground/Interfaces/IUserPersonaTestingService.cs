namespace AssistantDemo.Playground.Interfaces;

/// <summary>
/// Interface for testing the AI assistant with realistic user personas and scenarios
/// </summary>
public interface IUserPersonaTestingService
{
    /// <summary>
    /// Get all available user personas for testing
    /// </summary>
    Task<List<UserPersona>> GetAvailablePersonasAsync();
    
    /// <summary>
    /// Get conversation scenarios for a specific persona
    /// </summary>
    Task<List<ConversationScenario>> GetConversationScenariosAsync(string personaId);
    
    /// <summary>
    /// Run a complete conversation scenario with a persona
    /// </summary>
    Task<ConversationTestResult> RunConversationScenarioAsync(string personaId, string scenarioId, string tenantCode = "test");
    
    /// <summary>
    /// Run all scenarios for all personas
    /// </summary>
    Task<List<ConversationTestResult>> RunAllScenariosAsync(string tenantCode = "test");
    
    /// <summary>
    /// Generate a test report for all scenarios
    /// </summary>
    Task<TestReport> GenerateTestReportAsync(List<ConversationTestResult> results);
}
